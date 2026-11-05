using System.Text.RegularExpressions;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Interpreta resoluciones modelo escritas en pasos ("Paso 1: ...", "Paso 2: ...") y
/// respuestas finales ("Respuesta final: ...", "Resultado: ..."), para el revelado gradual
/// de las secciones de desarrollo.
/// </summary>
public static class ExamResolution
{
    private static readonly Regex StepMarker = new(
        @"^\s*paso\s*\d+\s*[:.)\-–—]?\s*",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex FinalAnswerLine = new(
        @"^\s*(?:respuesta|resultado|rta)\s*(?:final)?\s*[:.]\s*(?<answer>.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Quita el prefijo "Paso N:" de un paso ya separado.</summary>
    public static string CleanStep(string? step) =>
        string.IsNullOrWhiteSpace(step) ? string.Empty : StepMarker.Replace(step.Trim(), string.Empty).Trim();

    /// <summary>
    /// Separa una resolución en sus pasos cortando en cada línea que empiece con "Paso N".
    /// Si el texto no tiene pasos devuelve una lista vacía (se muestra como resolución entera).
    /// </summary>
    public static IReadOnlyList<string> SplitSteps(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        var steps = new List<string>();
        var current = new List<string>();
        var preamble = new List<string>();
        var inStep = false;

        foreach (var rawLine in Normalize(text).Split('\n'))
        {
            var line = rawLine.Trim();

            if (StepMarker.IsMatch(line))
            {
                Flush(steps, current, preamble, inStep);
                inStep = true;
                current.Add(StepMarker.Replace(line, string.Empty).Trim());
                continue;
            }

            if (inStep)
            {
                current.Add(line);
            }
            else if (line.Length > 0)
            {
                preamble.Add(line);
            }
        }

        Flush(steps, current, preamble, inStep);
        return steps;
    }

    /// <summary>
    /// Extrae la respuesta final si la última línea no vacía tiene la forma
    /// "Respuesta final: ...", "Resultado: ...", etc. Devuelve también el texto sin esa línea.
    /// </summary>
    public static (string? Answer, string Text) ExtractFinalAnswer(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return (null, text ?? string.Empty);
        }

        var normalized = Normalize(text);
        var lines = normalized.Split('\n').ToList();

        for (var index = lines.Count - 1; index >= 0; index--)
        {
            if (lines[index].Trim().Length == 0)
            {
                continue;
            }

            var match = FinalAnswerLine.Match(lines[index]);
            if (!match.Success)
            {
                break;
            }

            lines.RemoveAt(index);
            return (match.Groups["answer"].Value.Trim(), string.Join("\n", lines).Trim());
        }

        return (null, normalized.Trim());
    }

    private static void Flush(List<string> steps, List<string> current, List<string> preamble, bool inStep)
    {
        if (!inStep)
        {
            return;
        }

        var text = string.Join("\n", current).Trim();
        current.Clear();

        if (text.Length == 0)
        {
            return;
        }

        // El texto previo al primer "Paso N" (si lo hay) se muestra junto al paso 1.
        if (steps.Count == 0 && preamble.Count > 0)
        {
            text = string.Join("\n", preamble) + "\n" + text;
            preamble.Clear();
        }

        steps.Add(text);
    }

    private static string Normalize(string text) => text.Replace("\r\n", "\n").Replace('\r', '\n');
}
