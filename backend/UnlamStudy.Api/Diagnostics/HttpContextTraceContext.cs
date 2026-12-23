using UnlamStudy.Application.Abstractions.Diagnostics;

namespace UnlamStudy.Api.Diagnostics;

/// <summary>Obtiene el TraceId desde el HttpContext de la solicitud actual.</summary>
public sealed class HttpContextTraceContext : ITraceContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextTraceContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    public string? TraceId => _httpContextAccessor.HttpContext?.TraceIdentifier;
}
