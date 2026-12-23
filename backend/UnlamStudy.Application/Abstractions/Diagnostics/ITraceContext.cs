namespace UnlamStudy.Application.Abstractions.Diagnostics;

/// <summary>Expone el identificador de traza de la solicitud actual para correlacionar logs.</summary>
public interface ITraceContext
{
    /// <summary>Identificador de traza de la solicitud HTTP actual, o <c>null</c> fuera de una solicitud.</summary>
    string? TraceId { get; }
}

public static class TraceContextExtensions
{
    public const string MissingTraceId = "-";

    /// <summary>Devuelve el TraceId actual o un marcador legible cuando no hay contexto HTTP.</summary>
    public static string ResolveTraceId(this ITraceContext? traceContext)
    {
        var traceId = traceContext?.TraceId;
        return string.IsNullOrWhiteSpace(traceId) ? MissingTraceId : traceId;
    }
}
