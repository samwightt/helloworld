using Halcyon.Domain.Text.Wrapping;

namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// Sets text in newspaper columns: it wraps the text to a column width, fills the columns top to bottom, left to right, as evenly as
/// it can, and joins them side by side.
/// </summary>
internal static class ColumnLayout
{
    /// <summary>The fewest and most columns.</summary>
    public const int LeastColumns = 1, MostColumns = 12;

    /// <summary>The most space between columns.</summary>
    public const int MostGap = 20;

    /// <summary>
    /// Lays text out in columns.
    /// </summary>
    /// <param name="text">The text; paragraphs are separated by blank lines, which stay in the columns.</param>
    /// <param name="columns">How many columns, from <see cref="LeastColumns" /> to <see cref="MostColumns" />.</param>
    /// <param name="width">The width each column is wrapped to, from <see cref="TextWrapper.LeastWidth" /> to <see cref="TextWrapper.MostWidth" />.</param>
    /// <param name="gap">The spaces between columns, from 1 to <see cref="MostGap" />.</param>
    /// <param name="divider">A character drawn in the middle of the gap between columns, or <see langword="null" /> for none.</param>
    /// <returns>The lines of the page, without trailing spaces. A column is as wide as its longest line, so a word longer than <paramref name="width" /> stretches only its own column. Empty for empty text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A number is out of range.</exception>
    /// <exception cref="ArgumentException"><paramref name="divider" /> is a space or a control character.</exception>
    public static string Render(string text, int columns, int width, int gap, char? divider)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, LeastColumns);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(columns, MostColumns);
        ArgumentOutOfRangeException.ThrowIfLessThan(gap, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gap, MostGap);
        if (divider is { } mark && (char.IsWhiteSpace(mark) || char.IsControl(mark)))
        {
            throw new ArgumentException("The divider must be a visible character.", nameof(divider));
        }

        var wrapped = TextWrapper.Wrap(text, width);
        if (wrapped.Trim().Length == 0)
        {
            return "";
        }

        var lines = wrapped.Split('\n');
        var tall = (int)Math.Ceiling(lines.Length / (double)columns);
        var blocks = Enumerable.Range(0, columns).Select(index => lines.Skip(index * tall).Take(tall).ToList()).Where(block => block.Count > 0).ToList();
        var widths = blocks.Select(block => block.Max(line => line.Length)).ToList();
        var left = (gap - 1) / 2;
        var between = new string(' ', left) + (divider?.ToString() ?? " ") + new string(' ', gap - 1 - left);

        var rows = new List<string>();
        for (var row = 0; row < tall; row++)
        {
            var cells = blocks.Select((block, index) => (row < block.Count ? block[row] : "").PadRight(widths[index]));
            rows.Add(string.Join(between, cells).TrimEnd());
        }

        return string.Join('\n', rows);
    }
}
