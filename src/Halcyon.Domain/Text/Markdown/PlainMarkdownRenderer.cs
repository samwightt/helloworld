namespace Halcyon.Domain.Text.Markdown;

/// <summary>Renders Markdown as readable plain text.</summary>
internal sealed class PlainMarkdownRenderer : IMarkdownRenderer
{
    /// <inheritdoc />
    public string Heading(int level, string inline) =>
        level > 2 ? inline : $"{inline}\n{new string(level == 1 ? '=' : '-', Math.Max(inline.Length, 1))}";

    /// <inheritdoc />
    public string Paragraph(string inline) => inline;

    /// <inheritdoc />
    public string Quote(string inline) => $"> {inline}";

    /// <inheritdoc />
    public string Code(IReadOnlyList<string> lines) => string.Join('\n', lines.Select(line => "    " + line));

    /// <inheritdoc />
    public string List(bool ordered, IReadOnlyList<string> items) =>
        string.Join('\n', items.Select((item, index) => ordered ? $"{index + 1}. {item}" : $"- {item}"));

    /// <inheritdoc />
    public string Rule() => new('-', 20);

    /// <inheritdoc />
    public string Text(string text) => text;

    /// <inheritdoc />
    public string CodeSpan(string code) => code;

    /// <inheritdoc />
    public string Bold(string text) => text;

    /// <inheritdoc />
    public string Italic(string text) => text;

    /// <inheritdoc />
    public string Link(string text, string target) => $"{text} ({target})";
}
