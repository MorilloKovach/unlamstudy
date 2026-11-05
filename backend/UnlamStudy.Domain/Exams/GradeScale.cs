using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Tramo de la escala de notas: convierte un porcentaje a una nota entera.
/// </summary>
public sealed class GradeBand
{
    public int MinPercent { get; }

    public int MaxPercent { get; }

    public int Grade { get; }

    public GradeBand(int minPercent, int maxPercent, int grade)
    {
        if (minPercent < 0 || maxPercent > 100 || minPercent > maxPercent)
        {
            throw new DomainException($"Tramo de nota inválido: {minPercent}-{maxPercent}.");
        }

        if (grade is < 1 or > 10)
        {
            throw new DomainException($"La nota de un tramo debe estar entre 1 y 10 (recibido: {grade}).");
        }

        MinPercent = minPercent;
        MaxPercent = maxPercent;
        Grade = grade;
    }

    public bool Contains(int percentage) => percentage >= MinPercent && percentage <= MaxPercent;
}

/// <summary>
/// Escala de conversión de porcentaje (0-100) a nota (1-10).
/// Puede ser lineal (por defecto) o por tramos (por ejemplo, la escala de Inglés de la UNLaM).
/// </summary>
public sealed class GradeScale
{
    public const string PercentageName = "porcentaje";

    public const string EnglishName = "unlam_ingles";

    private readonly IReadOnlyList<GradeBand> _bands;

    public string Name { get; }

    public string Description { get; }

    public IReadOnlyList<GradeBand> Bands => _bands;

    public bool IsBandBased => _bands.Count > 0;

    public GradeScale(string name, string description, IReadOnlyList<GradeBand>? bands = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? PercentageName : name.Trim();
        Description = description ?? string.Empty;
        _bands = bands ?? Array.Empty<GradeBand>();
    }

    /// <summary>Escala lineal estándar: 1-100% se traduce a 1-10 proporcionalmente.</summary>
    public static GradeScale Percentage { get; } = new(
        PercentageName,
        "Escala porcentual estándar (1-100% → 1-10).");

    /// <summary>
    /// Escala del primer parcial de Inglés (UNLaM). Se aplica solo a las materias de Inglés.
    /// </summary>
    public static GradeScale English { get; } = new(
        EnglishName,
        "Escala de Inglés (UNLaM): tramos 96-100→10, 86-95→9, 76-85→8, 70-75→7, 66-69→6, 56-65→5, 50-55→4, 0-49→2.",
        new[]
        {
            new GradeBand(96, 100, 10),
            new GradeBand(86, 95, 9),
            new GradeBand(76, 85, 8),
            new GradeBand(70, 75, 7),
            new GradeBand(66, 69, 6),
            new GradeBand(56, 65, 5),
            new GradeBand(50, 55, 4),
            new GradeBand(0, 49, 2)
        });

    /// <summary>Resuelve una escala por su nombre (tolerante a mayúsculas y alias).</summary>
    public static GradeScale FromName(string? name) => (name ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "unlam_ingles" or "ingles" or "inglés" or "english" => English,
        _ => Percentage
    };

    public int GradeFor(int percentage)
    {
        var clamped = Math.Clamp(percentage, 0, 100);

        if (!IsBandBased)
        {
            // División entera: 100%→10, 90-99%→9, ... 10-19%→1, y por debajo se asegura la nota mínima 1.
            return Math.Clamp(clamped / 10, 1, 10);
        }

        foreach (var band in _bands)
        {
            if (band.Contains(clamped))
            {
                return band.Grade;
            }
        }

        return _bands.Min(band => band.Grade);
    }
}
