namespace UnlamStudy.Application.Abstractions.Security;

/// <summary>Servicio de hash y verificación de contraseñas.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
