namespace UnlamStudy.Domain.Enums;

/// <summary>
/// Estados del ciclo de vida de un recurso dentro del flujo de moderación.
/// </summary>
public enum ResourceStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
