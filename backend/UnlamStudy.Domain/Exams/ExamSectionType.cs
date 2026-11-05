namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Tipos de sección que puede contener un examen.
/// </summary>
public enum ExamSectionType
{
    /// <summary>Opción múltiple: enunciado + opciones + respuesta correcta.</summary>
    MultipleChoice = 0,

    /// <summary>Texto con huecos y una opción múltiple por hueco.</summary>
    ClozeChoice = 1,

    /// <summary>Texto con huecos completados con texto libre.</summary>
    Cloze = 2,

    /// <summary>Emparejar dos columnas (con opciones sobrantes posibles).</summary>
    Matching = 3,

    /// <summary>Ordenar palabras para formar una oración/pregunta.</summary>
    Unscramble = 4,

    /// <summary>Completar un diálogo asignando las preguntas de un banco.</summary>
    Dialogue = 5,

    /// <summary>Respuesta abierta auto-evaluada por el alumno.</summary>
    Open = 6
}
