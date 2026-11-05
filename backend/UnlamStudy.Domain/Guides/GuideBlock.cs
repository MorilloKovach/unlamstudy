using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Guides;

/// <summary>
/// Bloque de lectura de un tema: un subtítulo, un párrafo o una lista de viñetas.
/// </summary>
public sealed class GuideBlock
{
    public GuideBlockType Type { get; }

    public string? Text { get; }

    public IReadOnlyList<string> Items { get; }

    public GuideBlock(GuideBlockType type, string? text, IReadOnlyList<string>? items = null)
    {
        Type = type;

        if (type == GuideBlockType.List)
        {
            var cleanItems = (items ?? Array.Empty<string>())
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item.Trim())
                .ToList();

            if (cleanItems.Count == 0)
            {
                throw new DomainException("Una lista de la guía debe contener al menos un elemento.");
            }

            Text = null;
            Items = cleanItems;
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new DomainException("Los bloques de texto de la guía no pueden estar vacíos.");
        }

        Text = text.Trim();
        Items = Array.Empty<string>();
    }

    public static GuideBlock Paragraph(string text) => new(GuideBlockType.Paragraph, text);

    public static GuideBlock Heading(string text) => new(GuideBlockType.Heading, text);

    public static GuideBlock Bullets(IReadOnlyList<string> items) => new(GuideBlockType.List, null, items);
}
