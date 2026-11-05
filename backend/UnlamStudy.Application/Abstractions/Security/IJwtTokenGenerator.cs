using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Security;

/// <summary>Genera tokens JWT a partir de la identidad del usuario.</summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(User user, string csrfToken);
}
