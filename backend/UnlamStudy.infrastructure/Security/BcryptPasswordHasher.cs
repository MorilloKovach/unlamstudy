using UnlamStudy.Application.Abstractions.Security;

namespace UnlamStudy.Infrastructure.Security;

/// <summary>Implementación de hashing de contraseñas basada en BCrypt.Net-Next.</summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
