using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Middleware;

/// <summary>
/// Exige el header X-CSRF-Token en peticiones mutables autenticadas por cookie.
/// El token viaja como claim dentro del JWT y se entrega al frontend en la sesión.
/// </summary>
public class CsrfMiddleware
{
    public const string HeaderName = "X-CSRF-Token";

    private static readonly HashSet<string> SafeMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Get,
        HttpMethods.Head,
        HttpMethods.Options,
        HttpMethods.Trace
    };

    private readonly RequestDelegate _next;

    public CsrfMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (SafeMethods.Contains(context.Request.Method) ||
            context.User.Identity?.IsAuthenticated != true ||
            context.Request.Headers.ContainsKey("Authorization"))
        {
            await _next(context);
            return;
        }

        var expected = context.User.FindFirst(JwtTokenGenerator.CsrfClaim)?.Value;
        var received = context.Request.Headers[HeaderName].ToString();

        if (string.IsNullOrWhiteSpace(expected) ||
            string.IsNullOrWhiteSpace(received) ||
            !FixedTimeEquals(expected, received))
        {
            await WriteForbiddenAsync(context);
            return;
        }

        await _next(context);
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        return leftBytes.Length == rightBytes.Length &&
            CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }

    private static async Task WriteForbiddenAsync(HttpContext context)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Solicitud rechazada",
            Detail = "La protección CSRF no pudo validar la solicitud. Recargá la página e intentá de nuevo.",
            Instance = context.Request.Path
        };

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/problem+json";
        context.Response.Headers.CacheControl = "no-store";

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
