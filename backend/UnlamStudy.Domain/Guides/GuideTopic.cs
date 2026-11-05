using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Guides;

/// <summary>
/// Tema de una guía de estudio: su material de lectura y las rondas de
/// Verdadero/Falso y Multiple Choice.
/// </summary>
public sealed class GuideTopic
{
    public int Number { get; }

    public string Title { get; }

    public IReadOnlyList<GuideBlock> Content { get; }

    public IReadOnlyList<TrueFalseQuestion> TrueFalse { get; }

    public IReadOnlyList<MultipleChoiceQuestion> MultipleChoice { get; }

    public GuideTopic(
        int number,
        string title,
        IReadOnlyList<GuideBlock> content,
        IReadOnlyList<TrueFalseQuestion>? trueFalse = null,
        IReadOnlyList<MultipleChoiceQuestion>? multipleChoice = null)
    {
        if (number <= 0)
        {
            throw new DomainException("El número del tema debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Cada tema de la guía debe tener un título.");
        }

        if (content is null || content.Count == 0)
        {
            throw new DomainException($"El tema '{title.Trim()}' debe contener al menos un bloque de lectura.");
        }

        var trueFalseQuestions = trueFalse ?? Array.Empty<TrueFalseQuestion>();
        var multipleChoiceQuestions = multipleChoice ?? Array.Empty<MultipleChoiceQuestion>();

        if (trueFalseQuestions.Count == 0 && multipleChoiceQuestions.Count == 0)
        {
            throw new DomainException($"El tema '{title.Trim()}' debe contener al menos una pregunta.");
        }

        Number = number;
        Title = title.Trim();
        Content = content;
        TrueFalse = trueFalseQuestions;
        MultipleChoice = multipleChoiceQuestions;
    }

    public int QuestionCount => TrueFalse.Count + MultipleChoice.Count;
}
