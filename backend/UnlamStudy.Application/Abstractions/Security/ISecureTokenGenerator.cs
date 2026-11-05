namespace UnlamStudy.Application.Abstractions.Security;

/// <summary>Genera códigos, tokens aleatorios y hashes HMAC para el flujo OTP.</summary>
public interface ISecureTokenGenerator
{
    /// <summary>Genera un código numérico aleatorio criptográficamente seguro.</summary>
    string GenerateNumericCode(int length = 6);

    /// <summary>Genera un token opaco URL-safe.</summary>
    string GenerateToken(int byteLength = 32);

    /// <summary>Calcula el hash HMAC del código, ligado al identificador del desafío.</summary>
    string ComputeOtpHash(string challengeId, string code);

    /// <summary>Compara en tiempo constante el código recibido contra el hash esperado.</summary>
    bool VerifyOtp(string challengeId, string code, string expectedHash);
}
