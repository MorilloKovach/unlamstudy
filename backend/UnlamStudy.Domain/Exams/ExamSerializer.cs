using System.Text.Json.Nodes;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Serializa un <see cref="ExamDocument"/> a la forma canónica (escala + secciones).
/// La salida vuelve a interpretarse con <see cref="ExamJson.ParseDocument"/> sin pérdida.
/// </summary>
public static class ExamSerializer
{
    public static string ToJson(ExamDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var root = new JsonObject
        {
            ["evaluacion"] = string.Empty,
            ["descripcion"] = string.Empty,
            ["tipo"] = "practica",
            ["modelo"] = 0,
            ["escala"] = BuildScale(document.Scale),
            ["secciones"] = BuildSections(document)
        };

        return root.ToJsonString();
    }

    private static JsonNode BuildScale(GradeScale scale)
    {
        if (scale.Name == GradeScale.EnglishName)
        {
            return JsonValue.Create(GradeScale.EnglishName)!;
        }

        if (scale.Name == GradeScale.PercentageName || !scale.IsBandBased)
        {
            return JsonValue.Create(GradeScale.PercentageName)!;
        }

        return new JsonObject
        {
            ["nombre"] = scale.Name,
            ["descripcion"] = scale.Description,
            ["bandas"] = new JsonArray(scale.Bands
                .Select(band => (JsonNode)new JsonObject
                {
                    ["min"] = band.MinPercent,
                    ["max"] = band.MaxPercent,
                    ["nota"] = band.Grade
                })
                .ToArray())
        };
    }

    private static JsonArray BuildSections(ExamDocument document)
    {
        var sections = new JsonArray();

        foreach (var section in document.Sections)
        {
            var node = new JsonObject
            {
                ["id"] = section.Id,
                ["tipo"] = TypeName(section.Type),
                ["instruccion"] = section.Instruction
            };

            if (section.Items.Count > 0)
            {
                node["puntos"] = section.Items[0].Points;
            }

            if (section.Passage is not null)
            {
                node["texto"] = section.Passage;
            }

            switch (section.Type)
            {
                case ExamSectionType.Dialogue:
                    node["banco"] = ToArray(section.Options);
                    node["guion"] = BuildDialogue(section);
                    break;

                case ExamSectionType.Matching:
                    node["opciones"] = ToArray(section.Options);
                    node["items"] = new JsonArray(section.Items
                        .Select((item, index) => (JsonNode)new JsonObject
                        {
                            ["n"] = index + 1,
                            ["origen"] = item.Prompt ?? string.Empty,
                            ["respuesta"] = item.Expected
                        })
                        .ToArray());
                    break;

                case ExamSectionType.Unscramble:
                    node["items"] = new JsonArray(section.Items
                        .Select((item, index) => (JsonNode)new JsonObject
                        {
                            ["n"] = index + 1,
                            ["tokens"] = ToArray(SplitTokens(item.Prompt)),
                            ["respuesta"] = item.Expected
                        })
                        .ToArray());
                    break;

                case ExamSectionType.Cloze:
                    node["items"] = new JsonArray(section.Items
                        .Select((item, index) => (JsonNode)new JsonObject
                        {
                            ["n"] = index + 1,
                            ["respuesta"] = item.Expected
                        })
                        .ToArray());
                    break;

                case ExamSectionType.Open:
                    node["autoevaluacion"] = true;
                    node["items"] = new JsonArray(section.Items
                        .Select((item, index) => (JsonNode)BuildOpenItem(item, index))
                        .ToArray());
                    break;

                default:
                    node["items"] = new JsonArray(section.Items
                        .Select((item, index) => (JsonNode)new JsonObject
                        {
                            ["n"] = index + 1,
                            ["enunciado"] = item.Prompt ?? string.Empty,
                            ["opciones"] = ToArray(item.Options),
                            ["respuesta"] = item.Expected
                        })
                        .ToArray());
                    break;
            }

            sections.Add(node);
        }

        return sections;
    }

    private static JsonObject BuildOpenItem(ExamItem item, int index)
    {
        var node = new JsonObject
        {
            ["n"] = index + 1,
            ["enunciado"] = item.Prompt ?? string.Empty,
            ["modelo"] = item.Expected
        };

        if (item.Steps.Count > 0)
        {
            node["pasos"] = ToArray(item.Steps);
        }

        if (item.Answer is not null)
        {
            node["respuesta_final"] = item.Answer;
        }

        return node;
    }

    private static JsonArray BuildDialogue(ExamSection section)
    {
        var byKey = section.Items.ToDictionary(item => item.Key, item => item.Expected);

        return new JsonArray(section.Script
            .Select(turn =>
            {
                if (turn.IsBlank && turn.ItemKey is not null && byKey.TryGetValue(turn.ItemKey, out var answer))
                {
                    return (JsonNode)new JsonObject
                    {
                        ["rol"] = turn.Speaker,
                        ["texto"] = turn.Text,
                        ["hueco"] = true,
                        ["respuesta"] = answer
                    };
                }

                return new JsonObject
                {
                    ["rol"] = turn.Speaker,
                    ["texto"] = turn.Text
                };
            })
            .ToArray());
    }

    private static JsonArray ToArray(IEnumerable<string> values) =>
        new(values.Select(value => JsonValue.Create(value)).ToArray());

    private static IReadOnlyList<string> SplitTokens(string? prompt) =>
        string.IsNullOrWhiteSpace(prompt)
            ? Array.Empty<string>()
            : prompt.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    private static string TypeName(ExamSectionType type) => type switch
    {
        ExamSectionType.MultipleChoice => "multiple_choice",
        ExamSectionType.ClozeChoice => "cloze_choice",
        ExamSectionType.Cloze => "cloze",
        ExamSectionType.Matching => "matching",
        ExamSectionType.Unscramble => "unscramble",
        ExamSectionType.Dialogue => "dialogue",
        ExamSectionType.Open => "open",
        _ => "multiple_choice"
    };
}
