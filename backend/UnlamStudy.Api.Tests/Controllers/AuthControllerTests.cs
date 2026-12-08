using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using UnlamStudy.Api.Authentication;
using UnlamStudy.Api.Configuration;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Auth;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class AuthControllerTests
{
    private const string Email = "juan@alumno.unlam.edu.ar";
    private readonly Mock<IAuthService> _authService = new();

    private AuthController CreateController()
    {
        var cookieSettings = Options.Create(new AuthCookieSettings
        {
            Name = "unlam_session",
            Secure = false,
            SameSite = "Lax"
        });
        var jwtSettings = Options.Create(new JwtSettings { ExpiryMinutes = 60 });

        return new AuthController(_authService.Object, new AuthCookieWriter(cookieSettings, jwtSettings))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task Register_ShouldReturnAcceptedWithChallenge()
    {
        var expected = new AuthChallengeResponseDto(
            "challenge-id",
            Email,
            DateTime.UtcNow.AddMinutes(10),
            60);
        _authService
            .Setup(service => service.RegisterAsync(
                It.IsAny<RegisterRequestDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.Register(
            new RegisterRequestDto(Email, "secret12345", "Juan"),
            CancellationToken.None);

        var accepted = result.Result.Should().BeOfType<AcceptedResult>().Subject;
        accepted.StatusCode.Should().Be(StatusCodes.Status202Accepted);
        accepted.Value.Should().Be(expected);
    }

    [Fact]
    public async Task Login_WhenVerificationIsRequired_ShouldReturnAcceptedWithChallenge()
    {
        var expected = new AuthChallengeResponseDto(
            "challenge-id",
            Email,
            DateTime.UtcNow.AddMinutes(10),
            60);
        _authService
            .Setup(service => service.LoginAsync(
                It.IsAny<LoginRequestDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LoginResultDto(expected, null));
        var controller = CreateController();

        var result = await controller.Login(
            new LoginRequestDto(Email, "secret12345"),
            CancellationToken.None);

        var accepted = result.Should().BeOfType<AcceptedResult>().Subject;
        accepted.StatusCode.Should().Be(StatusCodes.Status202Accepted);
        accepted.Value.Should().Be(expected);
    }

    [Fact]
    public async Task Login_WhenVerificationIsNotRequired_ShouldWriteCookieAndReturnSession()
    {
        var user = new AuthUserDto(Guid.NewGuid(), Email, "Juan", "Student", 0);
        _authService
            .Setup(service => service.LoginAsync(
                It.IsAny<LoginRequestDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LoginResultDto(
                null,
                new AuthTokenResultDto(user, "jwt-token", "csrf-token")));
        var controller = CreateController();

        var result = await controller.Login(
            new LoginRequestDto(Email, "secret12345"),
            CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(new AuthSessionDto(user, "csrf-token"));
        var setCookie = controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain("unlam_session=jwt-token");
        controller.Response.Headers.CacheControl.ToString().Should().Be("no-store");
    }

    [Fact]
    public async Task VerifyLogin_ShouldWriteHttpOnlyCookieAndReturnSession()
    {
        var user = new AuthUserDto(Guid.NewGuid(), Email, "Juan", "Student", 0);
        var expected = new AuthTokenResultDto(user, "jwt-token", "csrf-token");
        _authService
            .Setup(service => service.VerifyLoginAsync(
                It.IsAny<VerifyOtpRequestDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = CreateController();

        var result = await controller.VerifyLogin(
            new VerifyOtpRequestDto("challenge-id", "123456"),
            CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(new AuthSessionDto(user, "csrf-token"));

        var setCookie = controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain("unlam_session=jwt-token");
        setCookie.Should().Contain("httponly");
        controller.Response.Headers.CacheControl.ToString().Should().Be("no-store");
    }

    [Fact]
    public async Task Session_WithValidClaims_ShouldReturnCurrentSession()
    {
        var userId = Guid.NewGuid();
        var user = new AuthUserDto(userId, Email, "Juan", "Student", 0);
        var expected = new AuthSessionDto(user, "csrf-token");
        _authService
            .Setup(service => service.GetSessionAsync(userId, "csrf-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var controller = CreateController();
        controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim(JwtTokenGenerator.UserIdClaim, userId.ToString()),
                new Claim(JwtTokenGenerator.CsrfClaim, "csrf-token")
            },
            "Test"));

        var result = await controller.Session(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(expected);
    }

    [Fact]
    public void Logout_ShouldDeleteSessionCookie()
    {
        var controller = CreateController();

        var result = controller.Logout();

        result.Should().BeOfType<NoContentResult>();
        var setCookie = controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain("unlam_session=");
    }
}
