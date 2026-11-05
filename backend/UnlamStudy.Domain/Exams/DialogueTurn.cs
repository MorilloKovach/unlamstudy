namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Turno de un diálogo. Si <see cref="ItemKey"/> no es nulo, el turno es un hueco a completar.
/// </summary>
public sealed class DialogueTurn
{
    public string Speaker { get; }

    public string Text { get; }

    public string? ItemKey { get; }

    public DialogueTurn(string speaker, string text, string? itemKey = null)
    {
        Speaker = string.IsNullOrWhiteSpace(speaker) ? "A" : speaker.Trim();
        Text = (text ?? string.Empty).Trim();
        ItemKey = string.IsNullOrWhiteSpace(itemKey) ? null : itemKey.Trim();
    }

    public bool IsBlank => ItemKey is not null;
}
