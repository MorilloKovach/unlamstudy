using FluentAssertions;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Domain.Tests.Guides;

public class GuideJsonTests
{
    private const string CanonicalJson = """
    {
      "titulo": "Resumen integrador",
      "descripcion": "Ocho temas con lectura y preguntas.",
      "temas": [
        {
          "numero": 1,
          "titulo": "Clasificación de organizaciones",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Según su finalidad" },
            { "tipo": "parrafo", "texto": "Las organizaciones pueden tener fines de lucro o no." },
            { "tipo": "lista", "items": ["S.R.L.", "S.A.", "U.T.E."] }
          ],
          "verdadero_falso": [
            { "enunciado": "Las ONG reparten excedentes.", "respuesta": false, "explicacion": "No los reparten." },
            { "enunciado": "La S.A. es una sociedad de capitales.", "respuesta": true, "explicacion": "Correcto." }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Qué sector integra la industria?",
              "opciones": ["Primario", "Secundario", "Terciario"],
              "respuesta": "Secundario",
              "explicacion": "Es el sector secundario."
            }
          ]
        },
        {
          "numero": 2,
          "titulo": "Trámites",
          "contenido": [
            { "tipo": "parrafo", "texto": "Los trámites se gestionan en el SIU." }
          ],
          "verdadero_falso": [
            { "enunciado": "El trámite es presencial.", "respuesta": false, "explicacion": "Es online." }
          ]
        }
      ]
    }
    """;

    [Fact]
    public void Parse_ShouldExtractMetadataTopicsAndBlocks()
    {
        var imported = GuideJson.Parse(CanonicalJson);

        imported.Title.Should().Be("Resumen integrador");
        imported.Description.Should().Be("Ocho temas con lectura y preguntas.");
        imported.Document.TopicCount.Should().Be(2);
        imported.Document.QuestionCount.Should().Be(4);

        var first = imported.Document.FindTopic(1)!;
        first.Title.Should().Be("Clasificación de organizaciones");
        first.Content.Should().HaveCount(3);
        first.Content[0].Type.Should().Be(GuideBlockType.Heading);
        first.Content[0].Text.Should().Be("Según su finalidad");
        first.Content[1].Type.Should().Be(GuideBlockType.Paragraph);
        first.Content[2].Type.Should().Be(GuideBlockType.List);
        first.Content[2].Items.Should().Equal("S.R.L.", "S.A.", "U.T.E.");
        first.TrueFalse.Should().HaveCount(2);
        first.TrueFalse[0].Answer.Should().BeFalse();
        first.MultipleChoice.Single().CorrectOption.Should().Be("Secundario");
    }

    [Fact]
    public void Parse_ShouldAcceptPropertyAliases()
    {
        var json = """
        {
          "title": "Alias",
          "topics": [
            {
              "n": 3,
              "nombre": "Tema con alias",
              "content": "Lectura en un único texto.",
              "truefalse": [
                { "statement": "Es un alias.", "answer": "verdadero", "feedback": "Sí lo es." }
              ],
              "multiple": [
                { "pregunta": "¿Cuál?", "opciones": ["A", "B"], "respuesta": "A", "justificacion": "Porque sí." }
              ]
            }
          ]
        }
        """;

        var imported = GuideJson.Parse(json);

        imported.Title.Should().Be("Alias");
        var topic = imported.Document.FindTopic(3)!;
        topic.Title.Should().Be("Tema con alias");
        topic.Content.Should().ContainSingle().Which.Type.Should().Be(GuideBlockType.Paragraph);
        topic.TrueFalse.Single().Answer.Should().BeTrue();
        topic.MultipleChoice.Single().CorrectOption.Should().Be("A");
    }

    [Fact]
    public void Parse_ShouldAcceptTopicsAsObjectKeyedByNumber()
    {
        var json = """
        {
          "temas": {
            "5": {
              "titulo": "Tema cinco",
              "contenido": ["Primer párrafo.", "Segundo párrafo."],
              "verdadero_falso": [ { "enunciado": "Afirmación.", "respuesta": true } ]
            }
          }
        }
        """;

        var imported = GuideJson.Parse(json);

        var topic = imported.Document.FindTopic(5)!;
        topic.Content.Should().HaveCount(2);
        topic.TrueFalse.Single().Statement.Should().Be("Afirmación.");
    }

    [Fact]
    public void Parse_ShouldAcceptMultipleChoiceByIndex()
    {
        var json = """
        {
          "temas": [
            {
              "titulo": "Tema",
              "contenido": "Texto.",
              "multiple_choice": [
                { "enunciado": "¿Cuál?", "opciones": ["A", "B"], "indice": 1 }
              ]
            }
          ]
        }
        """;

        var imported = GuideJson.Parse(json);

        imported.Document.FindTopic(1)!.MultipleChoice.Single().CorrectOption.Should().Be("B");
    }

    [Fact]
    public void Parse_WithEmptyJson_ShouldThrow()
    {
        var act = () => GuideJson.Parse("  ");

        act.Should().Throw<DomainException>().WithMessage("*vacía*");
    }

    [Fact]
    public void Parse_WithInvalidJson_ShouldThrow()
    {
        var act = () => GuideJson.Parse("{ not json");

        act.Should().Throw<DomainException>().WithMessage("*no es válido*");
    }

    [Fact]
    public void Parse_WithoutTopics_ShouldThrow()
    {
        var act = () => GuideJson.Parse("""{ "titulo": "x" }""");

        act.Should().Throw<DomainException>().WithMessage("*temas*");
    }

    [Fact]
    public void Parse_WhenTopicWithoutContent_ShouldThrow()
    {
        var json = """
        { "temas": [ { "titulo": "Tema", "verdadero_falso": [ { "enunciado": "x", "respuesta": true } ] } ] }
        """;

        var act = () => GuideJson.Parse(json);

        act.Should().Throw<DomainException>().WithMessage("*contenido*");
    }

    [Fact]
    public void Parse_WhenTrueFalseWithoutAnswer_ShouldThrow()
    {
        var json = """
        { "temas": [ { "titulo": "Tema", "contenido": "x", "verdadero_falso": [ { "enunciado": "x" } ] } ] }
        """;

        var act = () => GuideJson.Parse(json);

        act.Should().Throw<DomainException>().WithMessage("*Verdadero/Falso no indica 'respuesta'*");
    }

    [Fact]
    public void Parse_WhenMultipleChoiceWithoutAnswer_ShouldThrow()
    {
        var json = """
        { "temas": [ { "titulo": "Tema", "contenido": "x",
          "multiple_choice": [ { "enunciado": "x", "opciones": ["a", "b"] } ] } ] }
        """;

        var act = () => GuideJson.Parse(json);

        act.Should().Throw<DomainException>().WithMessage("*no indica 'respuesta'*");
    }

    [Fact]
    public void Parse_WhenAnswerNotAmongOptions_ShouldThrow()
    {
        var json = """
        { "temas": [ { "titulo": "Tema", "contenido": "x",
          "multiple_choice": [ { "enunciado": "x", "opciones": ["a", "b"], "respuesta": "c" } ] } ] }
        """;

        var act = () => GuideJson.Parse(json);

        act.Should().Throw<DomainException>().WithMessage("*no figura entre las opciones*");
    }

    [Fact]
    public void Serialize_AndParse_ShouldRoundTrip()
    {
        var imported = GuideJson.Parse(CanonicalJson);

        var json = GuideSerializer.ToJson(imported.Title, imported.Description, imported.Document);
        var roundTripped = GuideJson.ParseDocument(json);

        roundTripped.TopicCount.Should().Be(imported.Document.TopicCount);
        roundTripped.QuestionCount.Should().Be(imported.Document.QuestionCount);

        // La corrección debe arrojar el mismo resultado tras el round-trip.
        var before = imported.Document.CheckAnswer(1, GuideQuizKind.TrueFalse, 0, "falso");
        var after = roundTripped.CheckAnswer(1, GuideQuizKind.TrueFalse, 0, "falso");
        after.Should().Be(before);

        var mcBefore = imported.Document.CheckAnswer(1, GuideQuizKind.MultipleChoice, 0, "Secundario");
        var mcAfter = roundTripped.CheckAnswer(1, GuideQuizKind.MultipleChoice, 0, "Secundario");
        mcAfter.Should().Be(mcBefore);
    }
}
