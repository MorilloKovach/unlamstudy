using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UnlamStudy.Api.Authentication;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Auth;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly AuthCookieWriter _cookieWriter;

    public AuthController(IAuthService authService, AuthCookieWriter cookieWriter)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _cookieWriter = cookieWriter ?? throw new ArgumentNullException(nameof(cookieWriter));
    }

    /// <summary>Valida los datos y envía un código para completar el registro.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthChallengeResponseDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthChallengeResponseDto>> Register(
        [FromBody] RegisterRequestDto request,
        CancellationToken cancellationToken)
    {
        SetNoStore();
        var response = await _authService.RegisterAsync(request, GetIpAddress(), cancellationToken);
        return Accepted(response);
    }

    /// <summary>Verifica el código y crea la cuenta.</summary>
    [HttpPost("register/verify")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthSessionDto>> VerifyRegistration(
        [FromBody] VerifyOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        SetNoStore();
        var result = await _authService.VerifyRegistrationAsync(request, cancellationToken);
        _cookieWriter.Write(Response, result.Token);
        return Ok(new AuthSessionDto(result.User, result.CsrfToken));
    }

    /// <summary>
    /// Valida email y contraseña. Si la última verificación por correo está dentro
    /// de la ventana de confianza, abre la sesión sin enviar un código.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthChallengeResponseDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        SetNoStore();
        var result = await _authService.LoginAsync(request, GetIpAddress(), cancellationToken);

        if (result.Session is not null)
        {
            _cookieWriter.Write(Response, result.Session.Token);
            return Ok(new AuthSessionDto(result.Session.User, result.Session.CsrfToken));
        }

        return Accepted(result.Challenge);
    }

    /// <summary>Verifica el código de inicio de sesión y crea la cookie de sesión.</summary>
    [HttpPost("login/verify")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthSessionDto>> VerifyLogin(
        [FromBody] VerifyOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        SetNoStore();
        var result = await _authService.VerifyLoginAsync(request, cancellationToken);
        _cookieWriter.Write(Response, result.Token);
        return Ok(new AuthSessionDto(result.User, result.CsrfToken));
    }

    /// <summary>Reenvía el código de un desafío vigente.</summary>
    [HttpPost("otp/resend")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthChallengeResponseDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthChallengeResponseDto>> Resend(
        [FromBody] ResendOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        SetNoStore();
        var response = await _authService.ResendAsync(request, GetIpAddress(), cancellationToken);
        return Accepted(response);
    }

    /// <summary>Devuelve la sesión vigente y el token CSRF para el frontend.</summary>
    [HttpGet("session")]
    [Authorize]
    [ProducesResponseType(typeof(AuthSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthSessionDto>> Session(CancellationToken cancellationToken)
    {
        SetNoStore();

        var userIdClaim = User.FindFirst(JwtTokenGenerator.UserIdClaim)?.Value;
        var csrfToken = User.FindFirst(JwtTokenGenerator.CsrfClaim)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) || string.IsNullOrWhiteSpace(csrfToken))
        {
            throw new UnauthorizedAccessException("La sesión no es válida.");
        }

        var session = await _authService.GetSessionAsync(userId, csrfToken, cancellationToken);
        return Ok(session);
    }

    /// <summary>Cierra la sesión eliminando la cookie HttpOnly.</summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout()
    {
        SetNoStore();
        _cookieWriter.Delete(Response);
        return NoContent();
    }

    private string? GetIpAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private void SetNoStore() => Response.Headers.CacheControl = "no-store";
}
