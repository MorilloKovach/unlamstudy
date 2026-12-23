using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using UnlamStudy.Application.Abstractions.Diagnostics;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Auth;
using UnlamStudy.Application.Logging;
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
    private readonly ILogger<AuthService> _logger;
    private readonly ITraceContext? _traceContext;

    public AuthService(
        IUserRepository userRepository,
        IAuthChallengeRepository challengeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        ISecureTokenGenerator secureTokenGenerator,
        IEmailSender emailSender,
        IUnitOfWork unitOfWork,
        OtpSettings otpSettings,
        TimeProvider? timeProvider = null,
        ILogger<AuthService>? logger = null,
        ITraceContext? traceContext = null)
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
        _logger = logger ?? NullLogger<AuthService>.Instance;
        _traceContext = traceContext;
    }

    public async Task<AuthChallengeResponseDto> RegisterAsync(
        RegisterRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var maskedEmail = LogSanitizer.MaskEmail(request.Email);
        _logger.LogInformation(
            "Registro iniciado. TraceId={TraceId} Email={Email}",
            TraceId,
            maskedEmail);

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

        _logger.LogInformation(
            "Verificación de registro iniciada. TraceId={TraceId}",
            TraceId);

        var now = UtcNow;
        var challenge = await GetActiveChallengeAsync(
            request.ChallengeId,
            AuthChallengePurpose.Registration,
            now,
            cancellationToken);
        var maskedEmail = LogSanitizer.MaskEmail(challenge.Email);

        await VerifyCodeAsync(challenge, request.Code, now, cancellationToken);

        var existing = await _userRepository.GetByEmailAsync(challenge.Email, cancellationToken);
        challenge.Consume(now);

        if (existing is not null)
        {
            // Se consume el código antes de informar el conflicto: el correo ya fue
            // demostrado y no se permite reutilizar el mismo código.
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogWarning(
                "Verificación de registro rechazada: el email ya tiene una cuenta. TraceId={TraceId} Email={Email}",
                TraceId,
                maskedEmail);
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

        _logger.LogInformation(
            "Registro verificado y cuenta creada. TraceId={TraceId} Email={Email} UserId={UserId}",
            TraceId,
            maskedEmail,
            user.Id);

        return BuildTokenResult(user);
    }

    public async Task<LoginResultDto> LoginAsync(
        LoginRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var maskedRequestEmail = LogSanitizer.MaskEmail(request.Email);
        _logger.LogInformation(
            "Inicio de sesión solicitado. TraceId={TraceId} Email={Email}",
            TraceId,
            maskedRequestEmail);

        string email;
        try
        {
            email = User.NormalizeInstitutionalEmail(request.Email);
        }
        catch (DomainException)
        {
            _logger.LogWarning(
                "Inicio de sesión fallido. TraceId={TraceId} Email={Email} Reason={Reason}",
                TraceId,
                maskedRequestEmail,
                "FormatoEmailInvalido");
            throw new UnauthorizedAccessException("Las credenciales ingresadas son inválidas.");
        }

        var maskedEmail = LogSanitizer.MaskEmail(email);
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        var password = request.Password ?? string.Empty;
        var passwordHash = user?.PasswordHash ?? DummyPasswordHash;
        var passwordValid = _passwordHasher.Verify(password, passwordHash);

        if (user is null)
        {
            // El motivo interno queda solo en el log del backend; el cliente recibe
            // siempre el mismo mensaje genérico.
            _logger.LogWarning(
                "Inicio de sesión fallido. TraceId={TraceId} Email={Email} Reason={Reason}",
                TraceId,
                maskedEmail,
                "UsuarioInexistente");
            throw new UnauthorizedAccessException("Las credenciales ingresadas son inválidas.");
        }

        if (!passwordValid)
        {
            _logger.LogWarning(
                "Inicio de sesión fallido. TraceId={TraceId} Email={Email} Reason={Reason}",
                TraceId,
                maskedEmail,
                "ContrasenaIncorrecta");
            throw new UnauthorizedAccessException("Las credenciales ingresadas son inválidas.");
        }

        var now = UtcNow;

        // Mientras la última verificación por correo esté dentro de la ventana de
        // confianza, el login no vuelve a enviar un OTP. No se renueva la fecha acá:
        // el plazo se reinicia únicamente cuando se completa un código.
        if (!RequiresLoginVerification(user, now))
        {
            _logger.LogInformation(
                "Inicio de sesión exitoso sin OTP adicional. TraceId={TraceId} Email={Email} UserId={UserId}",
                TraceId,
                maskedEmail,
                user.Id);
            return new LoginResultDto(null, BuildTokenResult(user));
        }

        _logger.LogInformation(
            "Inicio de sesión válido; se requiere verificación OTP. TraceId={TraceId} Email={Email} UserId={UserId}",
            TraceId,
            maskedEmail,
            user.Id);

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

        _logger.LogInformation(
            "Verificación de inicio de sesión iniciada. TraceId={TraceId}",
            TraceId);

        var now = UtcNow;
        var challenge = await GetActiveChallengeAsync(
            request.ChallengeId,
            AuthChallengePurpose.Login,
            now,
            cancellationToken);
        var maskedEmail = LogSanitizer.MaskEmail(challenge.Email);

        await VerifyCodeAsync(challenge, request.Code, now, cancellationToken);

        if (challenge.UserId is null)
        {
            _logger.LogWarning(
                "Verificación de inicio de sesión rechazada: desafío sin usuario asociado. TraceId={TraceId} Email={Email}",
                TraceId,
                maskedEmail);
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        var user = await _userRepository.GetByIdAsync(challenge.UserId.Value, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning(
                "Verificación de inicio de sesión rechazada: usuario inexistente. TraceId={TraceId} Email={Email} UserId={UserId}",
                TraceId,
                maskedEmail,
                challenge.UserId.Value);
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        user.MarkEmailVerified(now);
        _userRepository.Update(user);
        challenge.Consume(now);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Inicio de sesión verificado y sesión emitida. TraceId={TraceId} Email={Email} UserId={UserId}",
            TraceId,
            maskedEmail,
            user.Id);

        return BuildTokenResult(user);
    }

    public async Task<AuthChallengeResponseDto> ResendAsync(
        ResendOtpRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        _logger.LogInformation(
            "Reenvío de OTP solicitado. TraceId={TraceId}",
            TraceId);

        if (string.IsNullOrWhiteSpace(request.ChallengeId))
        {
            _logger.LogWarning(
                "Reenvío de OTP rechazado: desafío vacío o inexistente. TraceId={TraceId}",
                TraceId);
            throw new DomainException("El código es inválido o expiró. Iniciá el proceso nuevamente.");
        }

        var now = UtcNow;
        var challenge = await _challengeRepository.GetByIdAsync(request.ChallengeId.Trim(), cancellationToken);
        if (challenge is null || challenge.IsConsumed)
        {
            _logger.LogWarning(
                "Reenvío de OTP rechazado: desafío inexistente o consumido. TraceId={TraceId}",
                TraceId);
            throw new DomainException("El código es inválido o expiró. Iniciá el proceso nuevamente.");
        }

        var maskedEmail = LogSanitizer.MaskEmail(challenge.Email);
        var elapsed = now - challenge.LastSentAt;
        if (elapsed < TimeSpan.FromSeconds(_otpSettings.ResendCooldownSeconds))
        {
            var remaining = Math.Max(
                1,
                (int)Math.Ceiling(
                    (_otpSettings.ResendCooldownSeconds - elapsed.TotalSeconds)));
            _logger.LogWarning(
                "Rate limit OTP (cooldown de reenvío). TraceId={TraceId} Email={Email} Rule={Rule} RetryAfterSeconds={RetryAfterSeconds}",
                TraceId,
                maskedEmail,
                "ResendCooldown",
                remaining);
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
        _logger.LogInformation(
            "Reenvío de OTP registrado en OtpRequestLogs. TraceId={TraceId} Email={Email} Purpose={Purpose} ExpiresAtUtc={ExpiresAtUtc:u}",
            TraceId,
            maskedEmail,
            challenge.Purpose,
            challenge.ExpiresAt);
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
        _logger.LogInformation(
            "Desafío OTP creado y registrado en OtpRequestLogs. TraceId={TraceId} Email={Email} Purpose={Purpose} ExpiresAtUtc={ExpiresAtUtc:u}",
            TraceId,
            LogSanitizer.MaskEmail(email),
            purpose,
            challenge.ExpiresAt);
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
            _logger.LogWarning(
                "Verificación OTP rechazada: falta el id de desafío. TraceId={TraceId} Purpose={Purpose}",
                TraceId,
                purpose);
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        var challenge = await _challengeRepository.GetByIdAsync(challengeId.Trim(), cancellationToken);
        if (challenge is null ||
            challenge.Purpose != purpose ||
            challenge.IsConsumed ||
            challenge.IsExpired(now))
        {
            _logger.LogWarning(
                "Verificación OTP rechazada: desafío inexistente, de otro propósito, consumido o expirado. TraceId={TraceId} Purpose={Purpose} Email={Email} ChallengeFound={ChallengeFound}",
                TraceId,
                purpose,
                LogSanitizer.MaskEmail(challenge?.Email),
                challenge is not null);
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
        var maskedEmail = LogSanitizer.MaskEmail(challenge.Email);

        if (challenge.IsConsumed || challenge.IsExpired(now))
        {
            _logger.LogWarning(
                "Código OTP rechazado: desafío expirado o consumido. TraceId={TraceId} Email={Email} Purpose={Purpose} Expired={Expired} Consumed={Consumed}",
                TraceId,
                maskedEmail,
                challenge.Purpose,
                challenge.IsExpired(now),
                challenge.IsConsumed);
            throw new DomainException("El código es inválido o expiró. Pedí uno nuevo.");
        }

        if (challenge.AttemptCount >= challenge.MaxAttempts)
        {
            _logger.LogWarning(
                "Código OTP rechazado: máximo de intentos alcanzado. TraceId={TraceId} Email={Email} Purpose={Purpose} Attempts={Attempts} MaxAttempts={MaxAttempts}",
                TraceId,
                maskedEmail,
                challenge.Purpose,
                challenge.AttemptCount,
                challenge.MaxAttempts);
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
            _logger.LogInformation(
                "Código OTP validado correctamente. TraceId={TraceId} Email={Email} Purpose={Purpose}",
                TraceId,
                maskedEmail,
                challenge.Purpose);
            return;
        }

        challenge.RegisterFailedAttempt();
        _logger.LogWarning(
            "Código OTP inválido. TraceId={TraceId} Email={Email} Purpose={Purpose} Attempt={Attempt} MaxAttempts={MaxAttempts}",
            TraceId,
            maskedEmail,
            challenge.Purpose,
            challenge.AttemptCount,
            challenge.MaxAttempts);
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
        var maskedEmail = LogSanitizer.MaskEmail(email);
        var windowStart = now.AddMinutes(-_otpSettings.SendWindowMinutes);
        var dayStart = now.AddDays(-1);

        var sendsInWindow = await _challengeRepository.CountRequestsByEmailSinceAsync(
            email,
            windowStart,
            cancellationToken);

        if (sendsInWindow >= _otpSettings.MaxSendsPerWindow)
        {
            var retryAfterSeconds = _otpSettings.SendWindowMinutes * 60;
            _logger.LogWarning(
                "Rate limit OTP (ventana de envíos). TraceId={TraceId} Email={Email} Rule={Rule} Sends={Sends} Limit={Limit} WindowMinutes={WindowMinutes} RetryAfterSeconds={RetryAfterSeconds}",
                TraceId,
                maskedEmail,
                "SendWindow",
                sendsInWindow,
                _otpSettings.MaxSendsPerWindow,
                _otpSettings.SendWindowMinutes,
                retryAfterSeconds);
            throw new RateLimitException(
                "Pediste demasiados códigos en poco tiempo. Esperá unos minutos.",
                retryAfterSeconds);
        }

        var sendsToday = await _challengeRepository.CountRequestsByEmailSinceAsync(
            email,
            dayStart,
            cancellationToken);

        if (sendsToday >= _otpSettings.MaxSendsPerDay)
        {
            _logger.LogWarning(
                "Rate limit OTP (límite diario). TraceId={TraceId} Email={Email} Rule={Rule} Sends={Sends} Limit={Limit} RetryAfterSeconds={RetryAfterSeconds}",
                TraceId,
                maskedEmail,
                "DailyLimit",
                sendsToday,
                _otpSettings.MaxSendsPerDay,
                3600);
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
            _logger.LogWarning(
                "Rate limit OTP (límite por conexión). TraceId={TraceId} Email={Email} Rule={Rule} SendsFromConnection={SendsFromConnection} Limit={Limit} RetryAfterSeconds={RetryAfterSeconds}",
                TraceId,
                maskedEmail,
                "IpMinuteLimit",
                sendsFromIp,
                _otpSettings.MaxSendsPerMinutePerIp,
                60);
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
        var maskedEmail = LogSanitizer.MaskEmail(challenge.Email);

        try
        {
            await _emailSender.SendOtpAsync(
                challenge.Email,
                code,
                challenge.ExpiresAt,
                challenge.Purpose,
                cancellationToken);
        }
        catch (EmailDeliveryException exception)
        {
            var errorType = exception.InnerException?.GetType().Name ?? exception.GetType().Name;
            _logger.LogError(
                "Entrega de correo OTP fallida. TraceId={TraceId} Email={Email} Purpose={Purpose} ErrorType={ErrorType}",
                TraceId,
                maskedEmail,
                challenge.Purpose,
                errorType);
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Error inesperado al enviar el código OTP. TraceId={TraceId} Email={Email} Purpose={Purpose} ExceptionType={ExceptionType}",
                TraceId,
                maskedEmail,
                challenge.Purpose,
                exception.GetType().Name);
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

    private string TraceId => _traceContext.ResolveTraceId();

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
