using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UnlamStudy.Domain.Guides;

/// <summary>
/// Serializa una <see cref="GuideDocument"/> a la forma canónica (temas con contenido y preguntas).
/// La salida vuelve a interpretarse con <see cref="GuideJson.ParseDocument"/> sin pérdida.
/// </summary>
public static class GuideSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string ToJson(GuideDocument document) => ToJson(string.Empty, string.Empty, document);

    public static string ToJson(string title, string description, GuideDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var root = new JsonObject
        {
            ["titulo"] = title ?? string.Empty,
            ["descripcion"] = description ?? string.Empty,
            ["temas"] = new JsonArray(document.Topics.Select(BuildTopic).ToArray())
        };

        return root.ToJsonString(Options);
    }

    private static JsonNode BuildTopic(GuideTopic topic) => new JsonObject
    {
        ["numero"] = topic.Number,
        ["titulo"] = topic.Title,
        ["contenido"] = new JsonArray(topic.Content.Select(BuildBlock).ToArray()),
        ["verdadero_falso"] = new JsonArray(topic.TrueFalse
            .Select(question => (JsonNode)new JsonObject
            {
                ["enunciado"] = question.Statement,
                ["respuesta"] = question.Answer,
                ["explicacion"] = question.Explanation
            })
            .ToArray()),
        ["multiple_choice"] = new JsonArray(topic.MultipleChoice
            .Select(question => (JsonNode)new JsonObject
            {
                ["enunciado"] = question.Prompt,
                ["opciones"] = new JsonArray(question.Options
                    .Select(option => JsonValue.Create(option))
                    .ToArray()),
                ["respuesta"] = question.CorrectOption,
                ["explicacion"] = question.Explanation
            })
            .ToArray())
    };

    private static JsonNode BuildBlock(GuideBlock block) => block.Type switch
    {
        GuideBlockType.Heading => new JsonObject
        {
            ["tipo"] = "subtitulo",
            ["texto"] = block.Text
        },
        GuideBlockType.List => new JsonObject
        {
            ["tipo"] = "lista",
            ["items"] = new JsonArray(block.Items.Select(item => JsonValue.Create(item)).ToArray())
        },
        _ => new JsonObject
        {
            ["tipo"] = "parrafo",
            ["texto"] = block.Text
        }
    };
}
