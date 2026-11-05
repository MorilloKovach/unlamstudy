namespace UnlamStudy.Application.Dtos.Exams;

/// <summary>Respuesta del alumno para un ítem de un examen.</summary>
public record ExamAnswerDto(Guid ExamId, string ItemKey, string Value);

/// <summary>Conjunto de respuestas a corregir (puede abarcar varios exámenes).</summary>
public record GradeExamRequestDto(IReadOnlyList<ExamAnswerDto> Answers);

/// <summary>Resultado de la corrección de un ítem.</summary>
public record ExamItemResultDto(
    Guid ExamId,
    string ItemKey,
    bool Correct,
    string Expected,
    string Given,
    int Points,
    int EarnedPoints);

/// <summary>Resultado agregado de una corrección, con la nota obtenida.</summary>
public record ExamGradeResponseDto(
    int Score,
    int Total,
    int Percentage,
    int Grade,
    string ScaleName,
    IReadOnlyList<ExamItemResultDto> Results);
