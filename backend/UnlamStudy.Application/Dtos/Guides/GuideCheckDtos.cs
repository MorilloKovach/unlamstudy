using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Application.Dtos.Guides;

/// <summary>Respuesta del estudiante a una pregunta puntual de la guía.</summary>
public record CheckGuideAnswerDto(
    int TopicNumber,
    GuideQuizKind Block,
    int Index,
    string Answer);

/// <summary>Resultado de corregir una respuesta: si acertó, la respuesta correcta y la explicación.</summary>
public record GuideCheckResultDto(
    bool Correct,
    string CorrectAnswer,
    string Explanation);
