using UnlamStudy.Application.Dtos.Exams;

namespace UnlamStudy.Application.Dtos.Me;

/// <summary>Resumen de la actividad de estudio del alumno.</summary>
public record LearningSummaryDto(
    int ExamAttempts,
    int GuidesCompleted,
    int TotalPointsEarned,
    int TotalPointsPossible,
    int AverageExamGrade,
    int AverageGuidePercentage);

/// <summary>Elemento del historial de estudio (examen rendido o guía completada).</summary>
public record ActivityItemDto(
    string Type,
    Guid TargetId,
    Guid SubjectId,
    string SubjectName,
    string Title,
    int Score,
    int Total,
    int Percentage,
    int? Grade,
    DateTime CreatedAt);

/// <summary>Progreso del alumno dentro de una materia.</summary>
public record SubjectProgressDto(
    Guid SubjectId,
    string SubjectName,
    string SubjectCode,
    int GuidesCompleted,
    int ExamsTaken,
    int AverageGrade);

/// <summary>Historial completo con resumen y progreso por materia.</summary>
public record MyActivityDto(
    LearningSummaryDto Summary,
    IReadOnlyList<ActivityItemDto> Recent,
    IReadOnlyList<SubjectProgressDto> Subjects);

/// <summary>Respuesta al registrar un intento de examen.</summary>
public record ExamAttemptResultDto(
    Guid AttemptId,
    int Score,
    int Total,
    int Percentage,
    int Grade,
    string ScaleName);

/// <summary>Respuesta al registrar una guía completada.</summary>
public record GuideCompletionResultDto(
    Guid CompletionId,
    int CorrectAnswers,
    int TotalQuestions,
    int Percentage);

/// <summary>Respuestas enviadas al registrar un intento de examen.</summary>
public record RecordExamAttemptDto(IReadOnlyList<ExamAnswerDto> Answers);

/// <summary>Resultado de una guía completada.</summary>
public record RecordGuideCompletionDto(int CorrectAnswers, int TotalQuestions);
