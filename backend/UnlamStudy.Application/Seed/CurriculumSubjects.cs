using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Seed;

/// <summary>
/// Materias del plan de estudios completo de Ingeniería en Informática
/// (UNLaM, carrera 201 — Plan 2023-1 vigente).
/// Reutiliza <see cref="FirstYearSubjects"/> para 1.º año y agrega las 49 materias
/// restantes de 2.º a 5.º año sin unidades temáticas iniciales.
/// </summary>
public static class CurriculumSubjects
{
    /// <summary>
    /// Construye la lista completa de materias del plan vigente (1.º a 5.º año).
    /// </summary>
    public static IReadOnlyList<Subject> Create()
    {
        var subjects = new List<Subject>(FirstYearSubjects.Create());
        subjects.AddRange(CreateUpperYears());
        return subjects;
    }

    /// <summary>
    /// Construye las materias restantes de 2.º a 5.º año del plan vigente,
    /// sin unidades temáticas iniciales para que puedan cargarse luego.
    /// </summary>
    public static IReadOnlyList<Subject> CreateUpperYears()
    {
        return new List<Subject>
        {
            // 2.º año (17 materias)
            Build("00902", "Inglés Nivel II", 2),
            Build("00912", "Computación Nivel II", 2),
            Build("03633", "Análisis Matemático II", 2),
            Build("03634", "Física II", 2),
            Build("03635", "Tópicos de Programación", 2),
            Build("03636", "Bases de Datos", 2),
            Build("03637", "Análisis de Sistemas", 2),
            Build("03638", "Arquitectura de Computadoras", 2),
            Build("03676", "Responsabilidad Social Universitaria", 2),
            Build("00903", "Inglés Nivel III", 2),
            Build("03639", "Análisis Matemático III", 2),
            Build("03640", "Algoritmos y Estructuras de Datos", 2),
            Build("03641", "Bases de Datos Aplicadas", 2),
            Build("03642", "Principios de Diseño de Sistemas", 2),
            Build("03643", "Redes de Computadoras", 2),
            Build("03644", "Gestión de las Organizaciones", 2),
            Build("03680", "Taller de Integración", 2),

            // 3.º año (13 materias)
            Build("00904", "Inglés Nivel IV", 3),
            Build("03645", "Álgebra y Geometría Analítica II", 3),
            Build("03646", "Paradigmas de Programación", 3),
            Build("03647", "Requisitos Avanzados", 3),
            Build("03648", "Diseño de Software", 3),
            Build("03649", "Sistemas Operativos", 3),
            Build("03650", "Seguridad de la Información", 3),
            Build("03675", "Práctica Profesional Supervisada", 3),
            Build("03651", "Probabilidad y Estadística", 3),
            Build("03652", "Programación Avanzada", 3),
            Build("03653", "Arquitectura de Sistemas Software", 3),
            Build("03654", "Virtualización de Hardware", 3),
            Build("03655", "Auditoría y Legislación", 3),

            // 4.º año (12 materias)
            Build("03656", "Estadística Aplicada", 4),
            Build("03657", "Autómatas y Gramáticas", 4),
            Build("03658", "Programación Concurrente", 4),
            Build("03659", "Gestión Aplicada al Desarrollo de Software I", 4),
            Build("03660", "Sistemas Operativos Avanzados", 4),
            Build("03661", "Gestión de Proyectos", 4),
            Build("03662", "Matemática Aplicada", 4),
            Build("03663", "Lenguajes y Compiladores", 4),
            Build("03664", "Inteligencia Artificial", 4),
            Build("03665", "Gestión Aplicada al Desarrollo de Software II", 4),
            Build("03666", "Seguridad Aplicada y Forensia", 4),
            Build("03667", "Gestión de la Calidad en Procesos de Sistemas", 4),

            // 5.º año (7 materias)
            Build("03668", "Inteligencia Artificial Aplicada", 5),
            Build("03669", "Innovación y Emprendedorismo", 5),
            Build("03670", "Ciencia de Datos", 5),
            Build("03672", "Electiva I", 5),
            Build("03673", "Electiva II", 5),
            Build("03674", "Electiva III", 5),
            Build("03671", "Proyecto Final de Carrera", 5)
        };
    }

    private static Subject Build(string code, string name, int year) =>
        new(Guid.NewGuid(), name, code, year);
}
