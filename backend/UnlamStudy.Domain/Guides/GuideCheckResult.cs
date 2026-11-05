namespace UnlamStudy.Domain.Guides;

/// <summary>Resultado de corregir la respuesta a una pregunta de la guía.</summary>
public sealed record GuideCheckResult(
    bool Correct,
    string CorrectAnswer,
    string Explanation);
