using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Guides;

/// <summary>
/// Documento de una guía de estudio: sus temas (lectura + rondas de preguntas).
/// Sabe corregir las respuestas de cada pregunta.
/// </summary>
public sealed class GuideDocument
{
    private readonly IReadOnlyList<GuideTopic> _topics;

    public IReadOnlyList<GuideTopic> Topics => _topics;

    public GuideDocument(IReadOnlyList<GuideTopic> topics)
    {
        if (topics is null || topics.Count == 0)
        {
            throw new DomainException("La guía debe contener al menos un tema.");
        }

        var duplicate = topics
            .GroupBy(topic => topic.Number)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate is not null)
        {
            throw new DomainException($"El número de tema {duplicate.Key} está repetido en la guía.");
        }

        _topics = topics;
    }

    public bool HasTopics => _topics.Count > 0;

    public int TopicCount => _topics.Count;

    public int QuestionCount => _topics.Sum(topic => topic.QuestionCount);

    public GuideTopic? FindTopic(int number) => _topics.FirstOrDefault(topic => topic.Number == number);

    /// <summary>
    /// Corrige la respuesta a una pregunta puntual y devuelve la respuesta correcta
    /// junto con la explicación para el estudiante.
    /// </summary>
    public GuideCheckResult CheckAnswer(int topicNumber, GuideQuizKind kind, int index, string? answer)
    {
        var topic = FindTopic(topicNumber)
            ?? throw new DomainException($"La guía no contiene el tema {topicNumber}.");

        if (kind == GuideQuizKind.TrueFalse)
        {
            if (index < 0 || index >= topic.TrueFalse.Count)
            {
                throw new DomainException(
                    $"El tema '{topic.Title}' no contiene una pregunta de Verdadero/Falso en la posición {index + 1}.");
            }

            var question = topic.TrueFalse[index];
            var value = GuideAnswerParser.ParseTrueFalse(answer);

            return new GuideCheckResult(
                value == question.Answer,
                question.Answer ? "Verdadero" : "Falso",
                question.Explanation);
        }

        if (index < 0 || index >= topic.MultipleChoice.Count)
        {
            throw new DomainException(
                $"El tema '{topic.Title}' no contiene una pregunta de Multiple Choice en la posición {index + 1}.");
        }

        var choice = topic.MultipleChoice[index];
        var chosen = GuideAnswerParser.ParseOptionIndex(choice.Options, answer);

        return new GuideCheckResult(
            chosen == choice.CorrectIndex,
            choice.CorrectOption,
            choice.Explanation);
    }
}
