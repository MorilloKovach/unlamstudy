namespace UnlamStudy.Domain.Enums;

/// <summary>
/// Tipos de recursos de estudio que se pueden compartir.
/// </summary>
public enum ResourceType
{
    Drive = 0,
    PdfLink = 1,
    Video = 2,
    Summary = 3,
    /// <summary>Apunte colaborativo escrito en Markdown y renderizado en la aplicación.</summary>
    Note = 4
}
