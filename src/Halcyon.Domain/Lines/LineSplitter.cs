namespace Halcyon.Domain.Lines;

/// <summary>
/// Splits text into lines the way the line-oriented subcommands expect.
/// </summary>
internal static class LineSplitter
{
    /// <summary>
    /// Splits <paramref name="text" /> into lines.
    /// </summary>
    /// <param name="text">The text; <c>\n</c> and <c>\r\n</c> end lines, and a final line break does not add an empty line.</param>
    /// <returns>The lines, without their line breaks; empty for empty text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static List<string> Split(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.Split('\n').Select(line => line.TrimEnd('\r')).ToList();
        if (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }
}
