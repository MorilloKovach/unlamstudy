namespace UnlamStudy.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se supera un límite de envíos o intentos.
/// </summary>
public class RateLimitException : Exception
{
    public RateLimitException(string message, int retryAfterSeconds)
        : base(message)
    {
        RetryAfterSeconds = Math.Max(1, retryAfterSeconds);
    }

    /// <summary>Segundos sugeridos antes de volver a intentar.</summary>
    public int RetryAfterSeconds { get; }
}
