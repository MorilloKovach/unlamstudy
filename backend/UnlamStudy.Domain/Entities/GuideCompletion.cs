using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Registro de una guía de estudio completada por un alumno, con su resultado en las
/// rondas de preguntas. Permite construir el historial y el progreso por materia.
/// </summary>
public class GuideCompletion
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid StudyGuideId { get; private set; }

    public int CorrectAnswers { get; private set; }

    public int TotalQuestions { get; private set; }

    public int Percentage { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Constructor requerido por EF Core.
    private GuideCompletion()
    {
    }

    public GuideCompletion(
        Guid id,
        Guid userId,
        Guid studyGuideId,
        int correctAnswers,
        int totalQuestions,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la guía completada no puede ser un Guid vacío.");
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException("La guía completada debe indicar el usuario.");
        }

        if (studyGuideId == Guid.Empty)
        {
            throw new DomainException("La guía completada debe indicar la guía.");
        }

        if (totalQuestions <= 0)
        {
            throw new DomainException("El total de preguntas debe ser mayor a cero.");
        }

        if (correctAnswers < 0 || correctAnswers > totalQuestions)
        {
            throw new DomainException("Las respuestas correctas deben estar entre cero y el total.");
        }

        Id = id;
        UserId = userId;
        StudyGuideId = studyGuideId;
        CorrectAnswers = correctAnswers;
        TotalQuestions = totalQuestions;
        Percentage = (int)Math.Round(correctAnswers * 100.0 / totalQuestions, MidpointRounding.AwayFromZero);
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }
}
