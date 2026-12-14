namespace Halcyon.Domain.Text.Framing;

/// <summary>Draws a border around text, optionally with a title set into the top edge.</summary>
internal static class TextFrame
{
    /// <summary>Surrounds <paramref name="text" /> with a border.</summary>
    /// <param name="text">The text to frame; one trailing line break is ignored.</param>
    /// <param name="style">The border characters.</param>
    /// <param name="padding">Spaces between the text and the left and right edges; at least 0.</param>
    /// <param name="title">A title for the top edge, or <see langword="null" /> or empty for none.</param>
    /// <returns>The framed lines, each as wide as the frame.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="padding" /> is negative.</exception>
    public static IReadOnlyList<string> Draw(string text, FrameStyle style, int padding, string? title = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(padding);
        var (topLeft, topRight, bottomLeft, bottomRight, horizontal, vertical) = Characters(style);
        var lines = text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        var hasTitle = !string.IsNullOrEmpty(title);
        var inner = Math.Max(lines.Max(line => line.Length) + 2 * padding, hasTitle ? title!.Length + 4 : 0);

        var top = hasTitle
            ? $"{topLeft}{horizontal} {title} {new string(horizontal, inner - title!.Length - 3)}{topRight}"
            : $"{topLeft}{new string(horizontal, inner)}{topRight}";
        var result = new List<string> { top };
        result.AddRange(lines.Select(line => $"{vertical}{new string(' ', padding)}{line}".PadRight(inner + 1) + vertical));
        result.Add($"{bottomLeft}{new string(horizontal, inner)}{bottomRight}");
        return result;
    }

    private static (char TopLeft, char TopRight, char BottomLeft, char BottomRight, char Horizontal, char Vertical) Characters(FrameStyle style) => style switch
    {
        FrameStyle.Single => ('┌', '┐', '└', '┘', '─', '│'),
        FrameStyle.Double => ('╔', '╗', '╚', '╝', '═', '║'),
        FrameStyle.Round => ('╭', '╮', '╰', '╯', '─', '│'),
        _ => ('+', '+', '+', '+', '-', '|'),
    };
}
