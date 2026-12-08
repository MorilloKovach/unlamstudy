namespace UnlamStudy.Application.Settings;

/// <summary>Configuración del flujo de códigos de un solo uso.</summary>
public class OtpSettings
{
    public const string SectionName = "Otp";

    /// <summary>Clave usada para calcular el HMAC de los códigos. Debe tener al menos 32 caracteres.</summary>
    public string HmacKey { get; set; } = string.Empty;

    public int CodeLifetimeMinutes { get; set; } = 10;

    public int MaxAttempts { get; set; } = 5;

    public int ResendCooldownSeconds { get; set; } = 60;

    public int SendWindowMinutes { get; set; } = 15;

    public int MaxSendsPerWindow { get; set; } = 3;

    public int MaxSendsPerDay { get; set; } = 10;

    public int MaxSendsPerMinutePerIp { get; set; } = 10;

    /// <summary>
    /// Días durante los que se confía en la última verificación por correo y el
    /// login puede abrir sesión sin pedir un código. Con 0 se pide siempre.
    /// </summary>
    public int LoginVerificationIntervalDays { get; set; } = 30;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(HmacKey) || HmacKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Falta configurar 'Otp:HmacKey' con al menos 32 caracteres. En desarrollo usá " +
                "'dotnet user-secrets set \"Otp:HmacKey\" \"<valor-aleatorio>\" --project UnlamStudy.Api'; " +
                "en producción, la variable de entorno 'Otp__HmacKey'.");
        }

        if (CodeLifetimeMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException("'Otp:CodeLifetimeMinutes' debe estar entre 1 y 60.");
        }

        if (MaxAttempts is < 1 or > 20)
        {
            throw new InvalidOperationException("'Otp:MaxAttempts' debe estar entre 1 y 20.");
        }

        if (ResendCooldownSeconds is < 10 or > 600)
        {
            throw new InvalidOperationException("'Otp:ResendCooldownSeconds' debe estar entre 10 y 600.");
        }

        if (SendWindowMinutes is < 1 or > 1440)
        {
            throw new InvalidOperationException("'Otp:SendWindowMinutes' debe estar entre 1 y 1440.");
        }

        if (MaxSendsPerWindow is < 1 or > 100)
        {
            throw new InvalidOperationException("'Otp:MaxSendsPerWindow' debe estar entre 1 y 100.");
        }

        if (MaxSendsPerDay is < 1 or > 1000)
        {
            throw new InvalidOperationException("'Otp:MaxSendsPerDay' debe estar entre 1 y 1000.");
        }

        if (MaxSendsPerMinutePerIp is < 1 or > 1000)
        {
            throw new InvalidOperationException("'Otp:MaxSendsPerMinutePerIp' debe estar entre 1 y 1000.");
        }

        if (LoginVerificationIntervalDays is < 0 or > 365)
        {
            throw new InvalidOperationException(
                "'Otp:LoginVerificationIntervalDays' debe estar entre 0 y 365. Usá 0 para pedir el código en cada login.");
        }
    }
}
