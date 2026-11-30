using UnlamStudy.Application.Dtos.Guides;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso sobre guías de estudio: importación, edición, moderación y corrección.</summary>
public interface IStudyGuideService
{
    /// <summary>
    /// Importa una guía desde su JSON. Toda guía subida por un usuario queda pendiente
    /// hasta que otro moderador o administrador la apruebe.
    /// </summary>
    Task<StudyGuideSummaryDto> ImportAsync(
        CreateStudyGuideDto request,
        Guid uploadedById,
        CancellationToken cancellationToken = default);

    /// <summary>Reemplaza el contenido de una guía existente a partir de su JSON editado.</summary>
    Task<StudyGuideSummaryDto> UpdateAsync(
        Guid id,
        UpdateStudyGuideDto request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudyGuideSummaryDto>> GetApprovedBySubjectAsync(
        Guid subjectId,
        CancellationToken cancellationToken = default);

    Task<StudyGuideDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Devuelve la forma canónica del JSON de la guía para editarla.</summary>
    Task<StudyGuideSourceDto> GetSourceAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Aprueba una guía pendiente; el revisor no puede ser su propio autor.</summary>
    Task<StudyGuideSummaryDto> ApproveAsync(
        Guid id,
        Guid reviewerId,
        CancellationToken cancellationToken = default);

    Task<StudyGuideSummaryDto> RejectAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Rechaza la guía dejando un motivo visible para su autor.</summary>
    Task<StudyGuideSummaryDto> RejectAsync(Guid id, string? reason, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudyGuideSummaryDto>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Corrige una respuesta y devuelve la respuesta correcta con su explicación.</summary>
    Task<GuideCheckResultDto> CheckAnswerAsync(
        Guid id,
        CheckGuideAnswerDto request,
        CancellationToken cancellationToken = default);
}
