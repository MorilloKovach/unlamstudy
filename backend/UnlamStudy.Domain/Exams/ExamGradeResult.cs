namespace UnlamStudy.Domain.Exams;

/// <summary>Respuesta enviada por el alumno para un ítem puntuable.</summary>
public sealed record ExamAnswer(string ItemKey, string Value);

/// <summary>Resultado de la corrección de un ítem.</summary>
public sealed record ExamItemResult(
    string ItemKey,
    bool Correct,
    string Expected,
    string Given,
    int Points,
    int EarnedPoints);

/// <summary>Resultado completo de rendir (o practicar) un conjunto de ítems.</summary>
public sealed record ExamGradeResult(
    int Score,
    int Total,
    int Percentage,
    int Grade,
    IReadOnlyList<ExamItemResult> Results)
{
    public static ExamGradeResult Empty { get; } =
        new(0, 0, 0, 1, Array.Empty<ExamItemResult>());
}
