namespace UnlamStudy.Application.Seed;

/// <summary>
/// Exámenes de ejemplo para la materia "Inglés Nivel I".
/// Son la forma canónica que acepta el importador y sirven para probar todos los tipos de sección.
/// </summary>
public static class EnglishMidTermExams
{
    /// <summary>Código de la materia de Inglés de primer año.</summary>
    public const string SubjectCode = "00901";

    /// <summary>Nombre de la materia de Inglés de primer año.</summary>
    public const string SubjectName = "Inglés Nivel I";

    public static IReadOnlyList<string> JsonDocuments => new[] { Model1 };

    private const string Model1 = """
    {
      "evaluacion": "Práctica Extra - Mid-Term exam I",
      "descripcion": "Equality, Diversity and Inclusion (modelo de ejemplo)",
      "tipo": "parcial_1",
      "modelo": 1,
      "escala": "unlam_ingles",
      "secciones": [
        {
          "id": "a",
          "tipo": "cloze_choice",
          "instruccion": "Complete the text with the appropriate option (3 points each).",
          "puntos": 3,
          "texto": "Universities are places where diversity …(1)… celebrated. Many students …(2)… from different backgrounds. In recent years, institutions …(3)… to become more inclusive. A report …(4)… that women …(5)… in science. The article …(6)… to recent studies and …(7)… a survey to all students. It concludes that both men and women …(8)… to be heard.",
          "items": [
            { "n": 1, "opciones": ["is", "are", "be"], "respuesta": "is" },
            { "n": 2, "opciones": ["come", "comes", "coming"], "respuesta": "come" },
            { "n": 3, "opciones": ["try", "tries", "are trying"], "respuesta": "are trying" },
            { "n": 4, "opciones": ["shows", "show", "showing"], "respuesta": "shows" },
            { "n": 5, "opciones": ["are underrepresented", "is underrepresented", "be underrepresented"], "respuesta": "are underrepresented" },
            { "n": 6, "opciones": ["refers", "refer", "referring"], "respuesta": "refers" },
            { "n": 7, "opciones": ["sent", "sends", "sending"], "respuesta": "sent" },
            { "n": 8, "opciones": ["deserve", "deserves", "deserving"], "respuesta": "deserve" }
          ]
        },
        {
          "id": "b",
          "tipo": "matching",
          "instruccion": "Match the columns. There is one extra option (3 points each).",
          "puntos": 3,
          "opciones": [
            "a famous writer.",
            "born in the 19th century.",
            "an important role.",
            "the local community.",
            "a leading researcher."
          ],
          "items": [
            { "n": 1, "origen": "George Eliot was", "respuesta": "born in the 19th century." },
            { "n": 2, "origen": "She played", "respuesta": "an important role." },
            { "n": 3, "origen": "They belonged to", "respuesta": "the local community." },
            { "n": 4, "origen": "She became", "respuesta": "a leading researcher." }
          ]
        },
        {
          "id": "c",
          "tipo": "unscramble",
          "instruccion": "Unjumble the following questions (6 points each).",
          "puntos": 6,
          "items": [
            { "tokens": ["does", "it", "happen", "in", "argentine", "universities"], "respuesta": "Does it happen in Argentine universities?" },
            { "tokens": ["what", "did", "she", "write", "about"], "respuesta": "What did she write about?" },
            { "tokens": ["how", "can", "we", "promote", "equality"], "respuesta": "How can we promote equality?" },
            { "tokens": ["why", "are", "some", "groups", "excluded"], "respuesta": "Why are some groups excluded?" },
            { "tokens": ["when", "did", "the", "movement", "start"], "respuesta": "When did the movement start?" }
          ]
        },
        {
          "id": "d",
          "tipo": "dialogue",
          "instruccion": "Complete the dialogue with the questions from the bank (2 points each).",
          "puntos": 2,
          "banco": [
            "Why do you think so?",
            "What kind of barriers?",
            "How can we change that?",
            "Do you think students can help?",
            "In what way?"
          ],
          "guion": [
            { "rol": "A", "texto": "In your opinion, are universities inclusive?" },
            { "rol": "B", "texto": "Well, that depends on the university." },
            { "rol": "A", "hueco": true, "respuesta": "Why do you think so?" },
            { "rol": "B", "texto": "Because some groups face barriers." },
            { "rol": "A", "hueco": true, "respuesta": "What kind of barriers?" },
            { "rol": "B", "texto": "Economic and cultural ones." },
            { "rol": "A", "hueco": true, "respuesta": "How can we change that?" },
            { "rol": "B", "texto": "With better public policies." },
            { "rol": "A", "hueco": true, "respuesta": "Do you think students can help?" },
            { "rol": "B", "texto": "Yes, definitely." },
            { "rol": "A", "hueco": true, "respuesta": "In what way?" }
          ]
        },
        {
          "id": "e",
          "tipo": "open",
          "instruccion": "Complete the ideas with your own words. Then self-assess your answer (6 points each).",
          "puntos": 6,
          "autoevaluacion": true,
          "items": [
            { "enunciado": "State-run universities …", "modelo": "are often more inclusive than private ones." },
            { "enunciado": "In my opinion, equality …", "modelo": "should be a priority for every government." },
            { "enunciado": "One example of exclusion is …", "modelo": "when students cannot afford study materials." },
            { "enunciado": "To promote inclusion, governments should …", "modelo": "invest more in public education." }
          ]
        }
      ]
    }
    """;
}
