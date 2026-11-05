using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Intento de un examen corregido en el servidor. Guarda el resultado para que el
/// alumno pueda ver su progreso y evolución en el tiempo.
/// </summary>
public class ExamAttempt
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid ExamId { get; private set; }

    /// <summary>Puntos obtenidos sobre el total del examen.</summary>
    public int Score { get; private set; }

    public int Total { get; private set; }

    public int Percentage { get; private set; }

    /// <summary>Nota según la escala del examen (1 a 10).</summary>
    public int Grade { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Constructor requerido por EF Core.
    private ExamAttempt()
    {
    }

    public ExamAttempt(
        Guid id,
        Guid userId,
        Guid examId,
        int score,
        int total,
        int percentage,
        int grade,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del intento no puede ser un Guid vacío.");
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException("El intento debe indicar el usuario que lo rindió.");
        }

        if (examId == Guid.Empty)
        {
            throw new DomainException("El intento debe indicar el examen rendido.");
        }

        if (total <= 0)
        {
            throw new DomainException("El total de puntos del intento debe ser mayor a cero.");
        }

        if (score < 0 || score > total)
        {
            throw new DomainException("El puntaje del intento debe estar entre cero y el total.");
        }

        if (percentage is < 0 or > 100)
        {
            throw new DomainException("El porcentaje del intento debe estar entre 0 y 100.");
        }

        if (grade is < 1 or > 10)
        {
            throw new DomainException("La nota del intento debe estar entre 1 y 10.");
        }

        Id = id;
        UserId = userId;
        ExamId = examId;
        Score = score;
        Total = total;
        Percentage = percentage;
        Grade = grade;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }
}
