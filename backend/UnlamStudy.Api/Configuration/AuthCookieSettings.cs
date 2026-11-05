namespace UnlamStudy.Api.Configuration;

/// <summary>Configuración de la cookie que transporta la sesión.</summary>
public class AuthCookieSettings
{
    public const string SectionName = "Auth:Cookie";

    public string Name { get; set; } = "unlam_session";

    public bool Secure { get; set; } = true;

    /// <summary>Valores admitidos: "None", "Lax", "Strict" o "Unspecified".</summary>
    public string SameSite { get; set; } = "None";

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new InvalidOperationException("'Auth:Cookie:Name' es obligatorio.");
        }

        if (!Enum.TryParse<Microsoft.AspNetCore.Http.SameSiteMode>(SameSite, ignoreCase: true, out var sameSite))
        {
            throw new InvalidOperationException(
                "'Auth:Cookie:SameSite' debe ser None, Lax, Strict o Unspecified.");
        }

        if (sameSite == Microsoft.AspNetCore.Http.SameSiteMode.None && !Secure)
        {
            throw new InvalidOperationException(
                "Una cookie con SameSite=None debe usar Secure=true.");
        }
    }

    public Microsoft.AspNetCore.Http.SameSiteMode GetSameSiteMode() =>
        Enum.Parse<Microsoft.AspNetCore.Http.SameSiteMode>(SameSite, ignoreCase: true);
}
