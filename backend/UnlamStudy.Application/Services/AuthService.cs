using System.Text;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Auth;
using UnlamStudy.Application.Settings;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Application.Services;

/// <inheritdoc cref="IAuthService" />
public class AuthService : IAuthService
{
    private const int MinimumPasswordLength = 10;
    private const int MaximumPasswordLength = 128;
    private const int MaximumPasswordBytes = 72;
    private const int MaximumFullNameLength = 200;

    // Hash BCrypt válido usado para igualar el tiempo de respuesta cuando el email no existe.
    private const string DummyPasswordHash =
        "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";

    private readonly IUserRepository _userRepository;
    private readonly IAuthChallengeRepository _challengeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly ISecureTokenGenerator _secureTokenGenerator;
    private readonly IEmailSender _emailSender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly OtpSettings _otpSettings;
    private readonly TimeProvider _timeProvider;

    public AuthService(
        IUserRepository userRepository,
        IAuthChallengeRepository challengeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        ISecureTokenGenerator secureTokenGenerator,
        IEmailSender emailSender,
        IUnitOfWork unitOfWork,
        OtpSettings otpSettings,
        TimeProvider? timeProvider = null)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _challengeRepository = challengeRepository ?? throw new ArgumentNullException(nameof(challengeRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _tokenGenerator = tokenGenerator ?? throw new ArgumentNullException(nameof(tokenGenerator));
        _secureTokenGenerator = secureTokenGenerator ?? throw new ArgumentNullException(nameof(secureTokenGenerator));
        _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _otpSettings = otpSettings ?? throw new ArgumentNullException(nameof(otpSettings));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<AuthChallengeResponseDto> RegisterAsync(
        RegisterRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var email = User.NormalizeInstitutionalEmail(request.Email);
        ValidatePassword(request.Password);
        var fullName = ValidateFullName(request.FullName);

        // El hash se calcula siempre, incluso si el email ya existe, para no filtrar
        // información por diferencias de tiempo.
        var passwordHash = _passwordHasher.Hash(request.Password);
        var now = UtcNow;

        var challenge = await CreateChallengeAsync(
            AuthChallengePurpose.Registration,
            email,
            now,
            ipAddress,
            userId: null,
            passwordHash,
            fullName,
            cancellationToken);

        return BuildChallengeResponse(challenge);
    }

    public async Task<AuthTokenResultDto> VerifyRegistrationAsync(
        VerifyOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var now = UtcNow;
        var challenge = await GetActiveChallengeAsync(
            request.ChallengeId,
            AuthChallengePurpose.Registration,
            now,
            cancellationToken);

        await VerifyCodeAsync(challenge, request.Code, now, cancellationToken);

        var existing = await _userRepository.GetByEmailAsync(challenge.Email, cancellationToken);
        challenge.Consume(now);

        if (existing is not null)
        {
            // Se consume el código antes de informar el conflicto: el correo ya fue
            // demostrado y no se permite reutilizar el mismo código.
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new DomainException("Ese email ya tiene una cuenta. Iniciá sesión.");
        }

        var user = new User(
            Guid.NewGuid(),
            challenge.Email,
            challenge.PasswordHash!,
            challenge.FullName!,
            UserRole.Student,
            now,
            now);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildTokenResult(user);
    }

    public async Task<LoginResultDto> LoginAsync(
        LoginRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        string email;
        try
        {
            email = User.NormalizeInstitutionalEmail(request.Email);
        }
        catch (DomainException)
        {
            throw new UnauthorizedAccessException("Las credenciales ingresadas son inválidas.");
        }

        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        var password = request.Password ?? string.Empty;
        var passwordHash = user?.PasswordHash ?? DummyPasswordHash;

        if (!_passwordHasher.Verify(password, passwordHash) || user is null)
        {
            throw new UnauthorizedAccessException("Las credenciales ingresadas son inválidas.");
        }

        var now = UtcNow;

        // Mientras la última verificación por correo esté dentro de la ventana de
        // confianza, el login no vuelve a enviar un OTP. No se renueva la fecha acá:
        // el plazo se reinicia únicamente cuando se completa un código.
        if (!RequiresLoginVerification(user, now))
        {
            return new LoginResultDto(null, BuildTokenResult(user));
        }

        var challenge = await CreateChallengeAsync(
            AuthChallengePurpose.Login,
            user.Email,
            now,
            ipAddress,
            user.Id,
            passwordHash: null,
            fullName: null,
            cancellationToken);

        return new LoginResultDto(BuildChallengeResponse(challenge), null);
    }

    public async Task<AuthTokenResultDto> VerifyLoginAsync(
        VerifyOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var now = UtcNow;
        var challenge = await GetActiveChallengeAsync(
            request.ChallengeId,
            AuthChallengePurpose.Login,
            now,
            cancellationToken);

        await VerifyCodeAsync(challenge, request.Code, now, cancellationToken);

        if (challenge.UserId is null)
        {
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        var user = await _userRepository.GetByIdAsync(challenge.UserId.Value, cancellationToken);
        if (user is null)
        {
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        user.MarkEmailVerified(now);
        _userRepository.Update(user);
        challenge.Consume(now);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildTokenResult(user);
    }

    public async Task<AuthChallengeResponseDto> ResendAsync(
        ResendOtpRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ChallengeId))
        {
            throw new DomainException("El código es inválido o expiró. Iniciá el proceso nuevamente.");
        }

        var now = UtcNow;
        var challenge = await _challengeRepository.GetByIdAsync(request.ChallengeId.Trim(), cancellationToken);
        if (challenge is null || challenge.IsConsumed)
        {
            throw new DomainException("El código es inválido o expiró. Iniciá el proceso nuevamente.");
        }

        var elapsed = now - challenge.LastSentAt;
        if (elapsed < TimeSpan.FromSeconds(_otpSettings.ResendCooldownSeconds))
        {
            var remaining = Math.Max(
                1,
                (int)Math.Ceiling(
                    (_otpSettings.ResendCooldownSeconds - elapsed.TotalSeconds)));
            throw new RateLimitException(
                $"Esperá {remaining} segundos antes de pedir otro código.",
                remaining);
        }

        await EnsureOtpSendAllowedAsync(challenge.Email, ipAddress, now, cancellationToken);

        var code = _secureTokenGenerator.GenerateNumericCode();
        challenge.RotateCode(
            _secureTokenGenerator.ComputeOtpHash(challenge.Id, code),
            now,
            now.AddMinutes(_otpSettings.CodeLifetimeMinutes));
        challenge.UpdateIpAddress(ipAddress);

        await _challengeRepository.AddRequestLogAsync(
            new OtpRequestLog(
                Guid.NewGuid(),
                challenge.Id,
                challenge.Email,
                challenge.Purpose,
                ipAddress,
                now),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await SendCodeAsync(challenge, code, cancellationToken);

        return BuildChallengeResponse(challenge);
    }

    public async Task<AuthSessionDto> GetSessionAsync(
        Guid userId,
        string csrfToken,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsEmailVerified)
        {
            throw new UnauthorizedAccessException("La sesión no es válida.");
        }

        return new AuthSessionDto(ToUserDto(user), csrfToken);
    }

    private async Task<AuthChallenge> CreateChallengeAsync(
        AuthChallengePurpose purpose,
        string email,
        DateTime now,
        string? ipAddress,
        Guid? userId,
        string? passwordHash,
        string? fullName,
        CancellationToken cancellationToken)
    {
        await EnsureOtpSendAllowedAsync(email, ipAddress, now, cancellationToken);

        var challengeId = _secureTokenGenerator.GenerateToken();
        var code = _secureTokenGenerator.GenerateNumericCode();
        var challenge = new AuthChallenge(
            challengeId,
            purpose,
            email,
            _secureTokenGenerator.ComputeOtpHash(challengeId, code),
            now,
            now.AddMinutes(_otpSettings.CodeLifetimeMinutes),
            _otpSettings.MaxAttempts,
            userId,
            passwordHash,
            fullName,
            ipAddress);

        await _challengeRepository.AddAsync(challenge, cancellationToken);
        await _challengeRepository.AddRequestLogAsync(
            new OtpRequestLog(Guid.NewGuid(), challenge.Id, email, purpose, ipAddress, now),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await SendCodeAsync(challenge, code, cancellationToken);

        return challenge;
    }

    private async Task<AuthChallenge> GetActiveChallengeAsync(
        string challengeId,
        AuthChallengePurpose purpose,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(challengeId))
        {
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        var challenge = await _challengeRepository.GetByIdAsync(challengeId.Trim(), cancellationToken);
        if (challenge is null ||
            challenge.Purpose != purpose ||
            challenge.IsConsumed ||
            challenge.IsExpired(now))
        {
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        return challenge;
    }

    private async Task VerifyCodeAsync(
        AuthChallenge challenge,
        string? code,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (challenge.IsConsumed || challenge.IsExpired(now))
        {
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        if (challenge.AttemptCount >= challenge.MaxAttempts)
        {
            challenge.Consume(now);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new DomainException("Usaste demasiados intentos. Pedí un código nuevo.");
        }

        var normalizedCode = (code ?? string.Empty).Trim();
        var validFormat = normalizedCode.Length == 6 && normalizedCode.All(char.IsDigit);
        var valid = validFormat &&
            _secureTokenGenerator.VerifyOtp(challenge.Id, normalizedCode, challenge.CodeHash);

        if (valid)
        {
            return;
        }

        challenge.RegisterFailedAttempt();
        if (challenge.AttemptCount >= challenge.MaxAttempts)
        {
            challenge.Consume(now);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
    }

    private async Task EnsureOtpSendAllowedAsync(
        string email,
        string? ipAddress,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var windowStart = now.AddMinutes(-_otpSettings.SendWindowMinutes);
        var dayStart = now.AddDays(-1);

        var sendsInWindow = await _challengeRepository.CountRequestsByEmailSinceAsync(
            email,
            windowStart,
            cancellationToken);

        if (sendsInWindow >= _otpSettings.MaxSendsPerWindow)
        {
            throw new RateLimitException(
                "Pediste demasiados códigos en poco tiempo. Esperá unos minutos.",
                _otpSettings.SendWindowMinutes * 60);
        }

        var sendsToday = await _challengeRepository.CountRequestsByEmailSinceAsync(
            email,
            dayStart,
            cancellationToken);

        if (sendsToday >= _otpSettings.MaxSendsPerDay)
        {
            throw new RateLimitException(
                "Alcanzaste el límite diario de códigos. Intentá más tarde.",
                3600);
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            return;
        }

        var sendsFromIp = await _challengeRepository.CountRequestsByIpSinceAsync(
            ipAddress,
            now.AddMinutes(-1),
            cancellationToken);

        if (sendsFromIp >= _otpSettings.MaxSendsPerMinutePerIp)
        {
            throw new RateLimitException(
                "Hiciste demasiados pedidos desde esta conexión. Esperá un minuto.",
                60);
        }
    }

    private async Task SendCodeAsync(
        AuthChallenge challenge,
        string code,
        CancellationToken cancellationToken)
    {
        try
        {
            await _emailSender.SendOtpAsync(
                challenge.Email,
                code,
                challenge.ExpiresAt,
                challenge.Purpose,
                cancellationToken);
        }
        catch (EmailDeliveryException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new EmailDeliveryException(
                "No pudimos enviar el código por correo. Intentá nuevamente en unos minutos.",
                exception);
        }
    }

    private AuthChallengeResponseDto BuildChallengeResponse(AuthChallenge challenge) => new(
        challenge.Id,
        challenge.Email,
        challenge.ExpiresAt,
        _otpSettings.ResendCooldownSeconds);

    private AuthTokenResultDto BuildTokenResult(User user)
    {
        var csrfToken = _secureTokenGenerator.GenerateToken();
        var token = _tokenGenerator.GenerateToken(user, csrfToken);
        return new AuthTokenResultDto(ToUserDto(user), token, csrfToken);
    }

    private static AuthUserDto ToUserDto(User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Role.ToString(),
        user.ReputationPoints);

    private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

    private bool RequiresLoginVerification(User user, DateTime now)
    {
        if (user.EmailVerifiedAt is null || _otpSettings.LoginVerificationIntervalDays <= 0)
        {
            return true;
        }

        var trustedWindow = TimeSpan.FromDays(_otpSettings.LoginVerificationIntervalDays);
        return now - user.EmailVerifiedAt.Value >= trustedWindow;
    }

    private static void ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinimumPasswordLength)
        {
            throw new DomainException(
                $"La contraseña debe tener al menos {MinimumPasswordLength} caracteres.");
        }

        if (password.Length > MaximumPasswordLength ||
            Encoding.UTF8.GetByteCount(password) > MaximumPasswordBytes)
        {
            throw new DomainException(
                "La contraseña es demasiado larga. Usá como máximo 72 bytes.");
        }
    }

    private static string ValidateFullName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("El nombre completo es obligatorio.");
        }

        var trimmed = fullName.Trim();
        if (trimmed.Length > MaximumFullNameLength)
        {
            throw new DomainException(
                $"El nombre completo no puede superar los {MaximumFullNameLength} caracteres.");
        }

        return trimmed;
    }
}
