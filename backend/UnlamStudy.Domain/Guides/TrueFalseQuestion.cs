using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Guides;

/// <summary>Afirmación de Verdadero/Falso con su explicación para el estudiante.</summary>
public sealed class TrueFalseQuestion
{
    public string Statement { get; }

    public bool Answer { get; }

    /// <summary>Explicación breve que se muestra cuando el estudiante responde mal.</summary>
    public string Explanation { get; }

    public TrueFalseQuestion(string statement, bool answer, string? explanation = null)
    {
        if (string.IsNullOrWhiteSpace(statement))
        {
            throw new DomainException("Cada pregunta de Verdadero/Falso debe tener un enunciado.");
        }

        Statement = statement.Trim();
        Answer = answer;
        Explanation = (explanation ?? string.Empty).Trim();
    }
}
