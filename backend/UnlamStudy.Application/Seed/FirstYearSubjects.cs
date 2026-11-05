using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Seed;

/// <summary>
/// Materias base de 1er año de Ingeniería en Informática (UNLaM, carrera 201 - Plan Nuevo).
/// Se generan con un número de unidades temáticas representativo por materia,
/// salvo las que tienen cargado el cronograma real de cátedra.
/// </summary>
public static class FirstYearSubjects
{
    public const int Year = 1;

    /// <summary>
    /// Construye la lista completa de materias de primer año con sus unidades.
    /// </summary>
    public static IReadOnlyList<Subject> Create()
    {
        var subjects = new List<Subject>
        {
            Build("03621", "Matemática Discreta",
                "Lógica proposicional y de predicados",
                "Teoría de conjuntos y relaciones",
                "Funciones y cardinalidad",
                "Inducción y recursión",
                "Combinatoria",
                "Grafos y árboles"),

            Build("03622", "Análisis Matemático I",
                "Números reales y sucesiones",
                "Límites y continuidad",
                "Derivadas y aplicaciones",
                "Integrales",
                "Series"),

            Build("03623", "Programación Inicial",
                "Introducción a los algoritmos",
                "Variables, tipos de datos y operadores",
                "Estructuras de control condicionales",
                "Estructuras de control iterativas",
                "Funciones y procedimientos",
                "Arreglos y cadenas"),

            // Unidades según el cronograma real de la cátedra (2.º cuatrimestre 2026).
            Build("03624", "Introducción a los Sistemas de Información",
                "Concepto de sistema y enfoque sistémico",
                "Sistemas de información en la organización y seguridad informática",
                "Resolución de problemas y proceso de construcción de software",
                "Ciclos de vida de desarrollo de software",
                "Stakeholders, roles y técnicas de elicitación",
                "Metodologías ágiles"),

            // Unidades según el cronograma real de la cátedra (2.º cuatrimestre 2026).
            Build("03625", "Sistemas de Numeración",
                "Introducción a la digitalización y tecnologías digitales",
                "Sistemas de numeración",
                "Códigos",
                "Aplicaciones de sistemas de numeración a redes"),

            Build("03626", "Principios de Calidad de Software",
                "Conceptos de calidad de software",
                "Normas y estándares (ISO/IEC 25010)",
                "Modelos y procesos de calidad",
                "Métricas e indicadores",
                "Aseguramiento de la calidad",
                "Verificación y testing"),

            // Unidades según el cronograma real de la cátedra (2.º cuatrimestre 2026).
            Build("00901", "Inglés Nivel I",
                "Module 1",
                "Module 2",
                "Module 3",
                "Module 4"),

            Build("00911", "Computación Nivel I",
                "Conceptos básicos de informática",
                "Sistema operativo y gestión de archivos",
                "Procesador de textos",
                "Planillas de cálculo",
                "Presentaciones",
                "Internet y herramientas colaborativas"),

            // Unidades según el cronograma real de la cátedra (2.º cuatrimestre 2026).
            Build("03627", "Álgebra y Geometría Analítica I",
                "Vectores geométricos",
                "Matrices, sistemas de ecuaciones lineales y determinantes",
                "Rectas y planos",
                "Aplicaciones"),

            Build("03628", "Física I",
                "Magnitudes y medición",
                "Cinemática",
                "Dinámica y leyes de Newton",
                "Trabajo y energía",
                "Cantidad de movimiento",
                "Rotación y equilibrio"),

            Build("03629", "Programación Estructurada Básica",
                "Repaso de estructuras de control",
                "Funciones y modularización",
                "Arreglos y matrices",
                "Cadenas de caracteres",
                "Registros y estructuras",
                "Archivos"),

            Build("03630", "Introducción a la Gestión de Requisitos",
                "Ingeniería de requisitos",
                "Elicitación de requisitos",
                "Análisis y modelado",
                "Especificación de requisitos",
                "Validación y verificación",
                "Gestión del cambio"),

            Build("03631", "Fundamentos de Sistemas Embebidos",
                "Introducción a los sistemas embebidos",
                "Sistemas digitales básicos",
                "Microcontroladores",
                "Entradas y salidas digitales",
                "Sensores y actuadores",
                "Programación de firmware"),

            // Unidades según el cronograma real de la cátedra (2.º cuatrimestre 2026, sábados).
            Build("03632", "Introducción a los Proyectos Informáticos",
                "Organización y estructuras organizacionales",
                "Micro y macroeconomía: mercados y punto de equilibrio",
                "Teoría General de Sistemas",
                "Productos y servicios: conceptos y desarrollo",
                "Desarrollo de software y gestión de requerimientos",
                "Funciones gerenciales: planificación, control y cadena de valor",
                "La decisión",
                "Ética y moral en las organizaciones")
        };

        return subjects;
    }

    private static Subject Build(string code, string name, params string[] unitTitles)
    {
        var subject = new Subject(Guid.NewGuid(), name, code, Year);

        for (var i = 0; i < unitTitles.Length; i++)
        {
            subject.AddUnit(i + 1, unitTitles[i]);
        }

        return subject;
    }
}
