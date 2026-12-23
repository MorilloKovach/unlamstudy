namespace UnlamStudy.Application.Logging;

/// <summary>Utilidades para no volcar datos personales ni secretos en los logs.</summary>
public static class LogSanitizer
{
    public const string MissingEmail = "(sin email)";

    /// <summary>
    /// Enmascara un email conservando solo la primera letra de la parte local y el dominio.
    /// Ejemplo: <c>marcos@alumno.unlam.edu.ar</c> se registra como <c>m***@alumno.unlam.edu.ar</c>.
    /// </summary>
    public static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return MissingEmail;
        }

        var trimmed = email.Trim();
        var separatorIndex = trimmed.IndexOf('@');
        if (separatorIndex <= 0 ||
            separatorIndex == trimmed.Length - 1 ||
            trimmed.IndexOf('@', separatorIndex + 1) >= 0 ||
            trimmed.Any(char.IsWhiteSpace))
        {
            return "***";
        }

        var domain = trimmed[(separatorIndex + 1)..];
        return $"{trimmed[0]}***@{domain}";
    }
}
