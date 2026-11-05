using System.Text.Json;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Guides;

/// <summary>Resultado de interpretar el JSON de una guía de estudio subida por un usuario.</summary>
public sealed record ImportedGuide(string Title, string Description, GuideDocument Document);

/// <summary>
/// Lector del JSON de guías de estudio. Es tolerante: acepta alias de propiedades
/// y formatos alternativos (por ejemplo, el contenido como un único texto).
/// La forma canónica que emite <see cref="GuideSerializer.ToJson(GuideDocument)"/>
/// vuelve a interpretarse sin pérdida.
/// </summary>
public static class GuideJson
{
    public static ImportedGuide Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new DomainException("La guía está vacía: se esperaba un objeto JSON.");
        }

        JsonDocument parsed;
        try
        {
            parsed = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new DomainException($"El JSON de la guía no es válido: {ex.Message}");
        }

        using (parsed)
        {
            var root = parsed.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new DomainException("La guía debe ser un objeto JSON con al menos la propiedad 'temas'.");
            }

            var title = (GetString(root, "titulo", "title", "nombre", "guia") ?? string.Empty).Trim();
            var description = (GetString(root, "descripcion", "description") ?? string.Empty).Trim();
            var topics = ParseTopics(root);

            return new ImportedGuide(title, description, new GuideDocument(topics));
        }
    }

    /// <summary>Interpreta la forma canónica persistida (temas con contenido y preguntas).</summary>
    public static GuideDocument ParseDocument(string? json) => Parse(json).Document;

    private static IReadOnlyList<GuideTopic> ParseTopics(JsonElement root)
    {
        if (!TryGetProperty(root, new[] { "temas", "topics", "unidades" }, out var element))
        {
            throw new DomainException("La guía no contiene 'temas'.");
        }

        var topics = new List<GuideTopic>();

        if (element.ValueKind == JsonValueKind.Array)
        {
            var index = 0;
            foreach (var raw in element.EnumerateArray())
            {
                index++;
                topics.Add(ParseTopic(raw, index));
            }
        }
        else if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                var number = int.TryParse(property.Name, out var parsedNumber) ? parsedNumber : topics.Count + 1;
                topics.Add(ParseTopic(property.Value, number));
            }
        }
        else
        {
            throw new DomainException("'temas' debe ser un arreglo o un objeto de temas.");
        }

        if (topics.Count == 0)
        {
            throw new DomainException("La guía no contiene temas válidos.");
        }

        return topics;
    }

    private static GuideTopic ParseTopic(JsonElement element, int fallbackNumber)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new DomainException("Cada tema de la guía debe ser un objeto JSON.");
        }

        var number = GetInt(element, "numero", "number", "n", "orden", "indice") ?? fallbackNumber;
        var title = GetString(element, "titulo", "title", "nombre", "tema") ?? string.Empty;
        var content = ParseContent(element);
        var trueFalse = ParseTrueFalse(element);
        var multipleChoice = ParseMultipleChoice(element);

        return new GuideTopic(number, title, content, trueFalse, multipleChoice);
    }

    private static IReadOnlyList<GuideBlock> ParseContent(JsonElement element)
    {
        if (!TryGetProperty(
                element,
                new[] { "contenido", "content", "lectura", "resumen", "apuntes", "texto" },
                out var value))
        {
            throw new DomainException("Cada tema de la guía debe incluir su material de lectura en 'contenido'.");
        }

        var blocks = new List<GuideBlock>();

        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                blocks.Add(GuideBlock.Paragraph(value.GetString() ?? string.Empty));
                break;

            case JsonValueKind.Array:
                foreach (var raw in value.EnumerateArray())
                {
                    if (raw.ValueKind == JsonValueKind.String)
                    {
                        var paragraph = raw.GetString();
                        if (!string.IsNullOrWhiteSpace(paragraph))
                        {
                            blocks.Add(GuideBlock.Paragraph(paragraph));
                        }

                        continue;
                    }

                    if (raw.ValueKind != JsonValueKind.Object)
                    {
                        continue;
                    }

                    var items = GetStringArray(raw, "items", "elementos", "vinetas", "bullets", "puntos");
                    var type = MapBlockType(GetString(raw, "tipo", "type")) ?? InferBlockType(raw, items);
                    var text = GetString(raw, "texto", "text");

                    if (type == GuideBlockType.List)
                    {
                        blocks.Add(GuideBlock.Bullets(items));
                    }
                    else if (!string.IsNullOrWhiteSpace(text))
                    {
                        blocks.Add(type == GuideBlockType.Heading
                            ? GuideBlock.Heading(text)
                            : GuideBlock.Paragraph(text));
                    }
                }

                break;

            default:
                throw new DomainException("'contenido' debe ser un texto o un arreglo de bloques.");
        }

        return blocks;
    }

    private static IReadOnlyList<TrueFalseQuestion> ParseTrueFalse(JsonElement element)
    {
        var questions = new List<TrueFalseQuestion>();

        if (!TryGetProperty(
                element,
                new[] { "verdadero_falso", "verdaderoFalso", "truefalse", "true_false", "vf", "booleanas" },
                out var value) ||
            value.ValueKind != JsonValueKind.Array)
        {
            return questions;
        }

        var index = 0;
        foreach (var raw in value.EnumerateArray())
        {
            index++;

            if (raw.ValueKind != JsonValueKind.Object)
            {
                throw new DomainException("Cada pregunta de Verdadero/Falso debe ser un objeto JSON.");
            }

            var statement = GetString(raw, "enunciado", "afirmacion", "statement", "pregunta", "texto", "consigna")
                ?? string.Empty;
            var answer = GetTrueFalse(raw, "respuesta", "answer", "correcta", "valor", "es_verdadero")
                ?? throw new DomainException(
                    $"El ítem {index} de Verdadero/Falso no indica 'respuesta' (true/false).");
            var explanation = GetString(raw, "explicacion", "explanation", "feedback", "justificacion", "porque");

            questions.Add(new TrueFalseQuestion(statement, answer, explanation));
        }

        return questions;
    }

    private static IReadOnlyList<MultipleChoiceQuestion> ParseMultipleChoice(JsonElement element)
    {
        var questions = new List<MultipleChoiceQuestion>();

        if (!TryGetProperty(
                element,
                new[] { "multiple_choice", "multipleChoice", "multiple", "mc", "opciones_multiples", "eleccion_multiple" },
                out var value) ||
            value.ValueKind != JsonValueKind.Array)
        {
            return questions;
        }

        var index = 0;
        foreach (var raw in value.EnumerateArray())
        {
            index++;

            if (raw.ValueKind != JsonValueKind.Object)
            {
                throw new DomainException("Cada pregunta de Multiple Choice debe ser un objeto JSON.");
            }

            var prompt = GetString(raw, "enunciado", "pregunta", "prompt", "consigna", "texto") ?? string.Empty;
            var options = GetStringArray(raw, "opciones", "options", "alternativas");
            var explanation = GetString(raw, "explicacion", "explanation", "feedback", "justificacion", "porque");
            var correctIndex = GetInt(raw, "indice", "index", "correcta_indice");
            var answer = GetString(raw, "respuesta", "answer", "correcta", "opcion_correcta");

            if (correctIndex is null && string.IsNullOrWhiteSpace(answer))
            {
                throw new DomainException($"La pregunta {index} de Multiple Choice no indica 'respuesta'.");
            }

            correctIndex ??= ResolveOptionIndex(options, answer!);

            questions.Add(new MultipleChoiceQuestion(prompt, options, correctIndex.Value, explanation));
        }

        return questions;
    }

    /// <summary>Busca la opción respondida por texto; si no coincide, intenta interpretarla como índice.</summary>
    private static int ResolveOptionIndex(IReadOnlyList<string> options, string answer)
    {
        for (var index = 0; index < options.Count; index++)
        {
            if (AnswerNormalizer.Matches(options[index], answer))
            {
                return index;
            }
        }

        if (int.TryParse(answer.Trim(), out var numeric))
        {
            return numeric;
        }

        throw new DomainException($"La respuesta '{answer}' no figura entre las opciones de la pregunta.");
    }

    private static GuideBlockType? MapBlockType(string? raw) => (raw ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "subtitulo" or "heading" or "titulo" or "encabezado" => GuideBlockType.Heading,
        "parrafo" or "paragraph" or "texto" or "p" => GuideBlockType.Paragraph,
        "lista" or "list" or "bullets" or "vinetas" or "viñetas" => GuideBlockType.List,
        _ => null
    };

    private static GuideBlockType InferBlockType(JsonElement element, IReadOnlyList<string> items)
    {
        if (items.Count > 0 && !HasAnyProperty(element, "texto", "text"))
        {
            return GuideBlockType.List;
        }

        return GuideBlockType.Paragraph;
    }

    private static bool? GetTrueFalse(JsonElement element, params string[] names)
    {
        if (!TryGetProperty(element, names, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Number when value.TryGetInt32(out var number) => number != 0,
            JsonValueKind.String => GuideAnswerParser.TryParseTrueFalse(value.GetString()),
            _ => null
        };
    }

    private static bool HasAnyProperty(JsonElement element, params string[] names) =>
        names.Any(name => TryGetProperty(element, new[] { name }, out _));

    private static bool TryGetProperty(JsonElement element, string[] names, out JsonElement value)
    {
        value = default;
        if (element.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        foreach (var name in names)
        {
            if (element.TryGetProperty(name, out value))
            {
                return true;
            }

            foreach (var property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }

        return false;
    }

    private static string? GetString(JsonElement element, params string[] names)
    {
        if (!TryGetProperty(element, names, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.ToString(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            _ => null
        };
    }

    private static int? GetInt(JsonElement element, params string[] names)
    {
        if (!TryGetProperty(element, names, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetInt32(out var number) => number,
            JsonValueKind.String when int.TryParse(value.GetString(), out var parsed) => parsed,
            _ => null
        };
    }

    private static IReadOnlyList<string> GetStringArray(JsonElement element, params string[] names)
    {
        if (!TryGetProperty(element, names, out var value))
        {
            return Array.Empty<string>();
        }

        if (value.ValueKind == JsonValueKind.String)
        {
            var single = value.GetString();
            return string.IsNullOrWhiteSpace(single) ? Array.Empty<string>() : new[] { single };
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        return value.EnumerateArray()
            .Select(item => item.ValueKind == JsonValueKind.String ? item.GetString() : item.ToString())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .ToList();
    }
}
