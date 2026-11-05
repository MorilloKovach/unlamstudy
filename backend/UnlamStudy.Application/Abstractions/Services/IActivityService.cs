using UnlamStudy.Application.Dtos.Me;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Registro y consulta de la actividad de estudio (prácticas y guías).</summary>
public interface IActivityService
{
    /// <summary>Corrige el examen en el servidor y guarda el intento del alumno.</summary>
    Task<ExamAttemptResultDto> RecordExamAttemptAsync(
        Guid userId,
        Guid examId,
        RecordExamAttemptDto request,
        CancellationToken cancellationToken = default);

    /// <summary>Guarda una guía completada con su resultado.</summary>
    Task<GuideCompletionResultDto> RecordGuideCompletionAsync(
        Guid userId,
        Guid guideId,
        RecordGuideCompletionDto request,
        CancellationToken cancellationToken = default);

    Task<MyActivityDto> GetMyActivityAsync(Guid userId, CancellationToken cancellationToken = default);
}
