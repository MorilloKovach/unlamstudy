namespace UnlamStudy.Infrastructure.Email;

/// <summary>Configuración del proveedor de correo transaccional.</summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>Valores admitidos: "Logging" (solo desarrollo) o "Smtp".</summary>
    public string Provider { get; set; } = "Logging";

    public string FromAddress { get; set; } = string.Empty;

    public string FromName { get; set; } = "UNLaM Study";

    public SmtpSettings Smtp { get; set; } = new();

    public void Validate(bool isDevelopment)
    {
        if (!string.Equals(Provider, "Logging", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(Provider, "Smtp", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("'Email:Provider' debe ser 'Logging' o 'Smtp'.");
        }

        if (string.Equals(Provider, "Logging", StringComparison.OrdinalIgnoreCase) && !isDevelopment)
        {
            throw new InvalidOperationException(
                "El proveedor de correo 'Logging' solo se permite en Development. Configurá 'Email:Provider=Smtp'.");
        }

        if (string.Equals(Provider, "Smtp", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(FromAddress) || !FromAddress.Contains('@', StringComparison.Ordinal))
            {
                throw new InvalidOperationException("'Email:FromAddress' debe ser un correo válido.");
            }

            if (string.IsNullOrWhiteSpace(Smtp.Host))
            {
                throw new InvalidOperationException("'Email:Smtp:Host' es obligatorio.");
            }

            if (Smtp.Port is < 1 or > 65535)
            {
                throw new InvalidOperationException("'Email:Smtp:Port' no es válido.");
            }

            if (!isDevelopment &&
                (string.IsNullOrWhiteSpace(Smtp.UserName) || string.IsNullOrWhiteSpace(Smtp.Password)))
            {
                throw new InvalidOperationException(
                    "'Email:Smtp:UserName' y 'Email:Smtp:Password' son obligatorios en producción.");
            }
        }
    }
}

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 587;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool EnableSsl { get; set; } = true;

    public int TimeoutSeconds { get; set; } = 15;
}
