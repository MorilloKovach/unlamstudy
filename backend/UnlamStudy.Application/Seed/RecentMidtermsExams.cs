using System.Text.Json.Nodes;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Application.Seed;

/// <summary>
/// Exámenes jugables construidos a partir de la guía "Primer parcial — Repaso de los 2 temas"
/// (mismas preguntas y respuestas), para que el parcial también se pueda "rendir" desde la
/// sección de exámenes. Cada Verdadero/Falso se convierte en una opción múltiple con las
/// opciones Verdadero y Falso.
/// </summary>
public static class RecentMidtermsExams
{
    /// <summary>Código de la materia de primer año.</summary>
    public const string SubjectCode = RecentMidtermsGuide.SubjectCode;

    /// <summary>Títulos de los exámenes generados; se usan para no volver a importarlos.</summary>
    public static IReadOnlyList<string> Titles { get; } = new[]
    {
        "Primer parcial — Tema 1 (preguntas reales)",
        "Primer parcial — Tema 2 (preguntas reales)"
    };

    private static readonly (string Type, int Model)[] Metadata =
    {
        ("parcial_1", 1),
        ("parcial_1", 2)
    };

    /// <summary>Genera un documento JSON de examen por cada tema (parcial) de la guía de repaso.</summary>
    public static IReadOnlyList<string> BuildJsonDocuments()
    {
        var document = GuideJson.Parse(RecentMidtermsGuide.JsonDocument).Document;

        if (document.Topics.Count != Titles.Count)
        {
            throw new InvalidOperationException(
                $"La guía de parciales tiene {document.Topics.Count} temas; se esperaban {Titles.Count}.");
        }

        var documents = new List<string>(document.Topics.Count);

        for (var index = 0; index < document.Topics.Count; index++)
        {
            documents.Add(BuildExam(document.Topics[index], Titles[index], Metadata[index].Type, Metadata[index].Model));
        }

        return documents;
    }

    private static string BuildExam(GuideTopic topic, string title, string type, int model)
    {
        var sections = new JsonArray();

        if (topic.TrueFalse.Count > 0)
        {
            var items = new JsonArray();
            foreach (var question in topic.TrueFalse)
            {
                items.Add(new JsonObject
                {
                    ["enunciado"] = question.Statement,
                    ["opciones"] = new JsonArray("Verdadero", "Falso"),
                    ["respuesta"] = question.Answer ? "Verdadero" : "Falso"
                });
            }

            sections.Add(new JsonObject
            {
                ["id"] = "vf",
                ["tipo"] = "multiple_choice",
                ["instruccion"] = "Verdadero o falso: elegí la opción correcta en cada afirmación.",
                ["puntos"] = 1,
                ["items"] = items
            });
        }

        if (topic.MultipleChoice.Count > 0)
        {
            var items = new JsonArray();
            foreach (var question in topic.MultipleChoice)
            {
                var options = new JsonArray();
                foreach (var option in question.Options)
                {
                    options.Add(option);
                }

                items.Add(new JsonObject
                {
                    ["enunciado"] = question.Prompt,
                    ["opciones"] = options,
                    ["respuesta"] = question.CorrectOption
                });
            }

            sections.Add(new JsonObject
            {
                ["id"] = "mc",
                ["tipo"] = "multiple_choice",
                ["instruccion"] = "Elegí la opción correcta.",
                ["puntos"] = 1,
                ["items"] = items
            });
        }

        var root = new JsonObject
        {
            ["evaluacion"] = title,
            ["descripcion"] = $"Preguntas del tema {model} del primer parcial tomado la semana pasada, para rendir con corrección al final.",
            ["tipo"] = type,
            ["modelo"] = model,
            ["secciones"] = sections
        };

        return root.ToJsonString();
    }
}
