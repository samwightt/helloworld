using System.Text;

namespace Halcyon.Domain.Tables;

/// <summary>How a table is drawn.</summary>
internal enum TableStyle
{
    /// <summary>Columns padded and separated by two spaces, with a dashed line under the header.</summary>
    Plain,

    /// <summary>A GitHub-flavoured Markdown table.</summary>
    Markdown,

    /// <summary>A box drawn with <c>+</c>, <c>-</c> and <c>|</c>.</summary>
    Box,
}

/// <summary>How the text sits inside its column.</summary>
internal enum CellAlignment
{
    /// <summary>Against the left edge.</summary>
    Left,

    /// <summary>Against the right edge.</summary>
    Right,

    /// <summary>In the middle (an odd spare space goes on the right).</summary>
    Center,
}

/// <summary>Draws rows of fields as an aligned text table.</summary>
internal static class TextTable
{
    /// <summary>Draws a table.</summary>
    /// <param name="rows">The rows; short rows are padded with empty cells. Line breaks inside a cell are shown as spaces.</param>
    /// <param name="style">How to draw it.</param>
    /// <param name="hasHeader">Whether the first row is a header (set apart from the rest by a rule).</param>
    /// <param name="alignment">How cells sit in their columns.</param>
    /// <returns>The table, lines joined by <c>\n</c>; empty when there are no rows. No line has trailing spaces except in the Box and Markdown styles, which end with a border.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rows"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="style"/> or <paramref name="alignment"/> is not a defined value.</exception>
    public static string Render(IReadOnlyList<IReadOnlyList<string>> rows, TableStyle style, bool hasHeader, CellAlignment alignment)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (!Enum.IsDefined(style))
        {
            throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown table style.");
        }

        if (!Enum.IsDefined(alignment))
        {
            throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "Unknown alignment.");
        }

        if (rows.Count == 0)
        {
            return "";
        }

        var columns = rows.Max(row => row.Count);
        var cells = rows.Select(row => Enumerable.Range(0, columns).Select(column => column < row.Count ? Flatten(row[column]) : "").ToArray()).ToArray();
        var widths = Enumerable.Range(0, columns).Select(column => Math.Max(style == TableStyle.Markdown ? 3 : 1, cells.Max(row => row[column].Length))).ToArray();
        var lines = new List<string>();
        switch (style)
        {
            case TableStyle.Plain:
                for (var index = 0; index < cells.Length; index++)
                {
                    lines.Add(string.Join("  ", cells[index].Select((cell, column) => Pad(cell, widths[column], alignment))).TrimEnd());
                    if (hasHeader && index == 0)
                    {
                        lines.Add(string.Join("  ", widths.Select(width => new string('-', width))));
                    }
                }

                break;
            case TableStyle.Markdown:
                for (var index = 0; index < cells.Length; index++)
                {
                    lines.Add(Bar(cells[index].Select((cell, column) => Pad(cell.Replace("|", "\\|"), widths[column] + (cell.Contains('|') ? cell.Count(c => c == '|') : 0), alignment)), "| ", " | ", " |"));
                    if (hasHeader && index == 0)
                    {
                        lines.Add(Bar(widths.Select(width => Rule(width, alignment)), "| ", " | ", " |"));
                    }
                }

                break;
            default:
                var border = "+" + string.Concat(widths.Select(width => new string('-', width + 2) + "+"));
                lines.Add(border);
                for (var index = 0; index < cells.Length; index++)
                {
                    lines.Add(Bar(cells[index].Select((cell, column) => Pad(cell, widths[column], alignment)), "| ", " | ", " |"));
                    if (hasHeader && index == 0 && cells.Length > 1)
                    {
                        lines.Add(border);
                    }
                }

                lines.Add(border);
                break;
        }

        return string.Join('\n', lines);
    }

    private static string Flatten(string cell) => cell.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');

    private static string Bar(IEnumerable<string> cells, string start, string between, string end) => start + string.Join(between, cells) + end;

    private static string Rule(int width, CellAlignment alignment) => alignment switch
    {
        CellAlignment.Right => new string('-', width - 1) + ":",
        CellAlignment.Center => ":" + new string('-', width - 2) + ":",
        _ => new string('-', width),
    };

    private static string Pad(string cell, int width, CellAlignment alignment)
    {
        var spare = Math.Max(0, width - cell.Length);
        return alignment switch
        {
            CellAlignment.Right => new string(' ', spare) + cell,
            CellAlignment.Center => new string(' ', spare / 2) + cell + new string(' ', spare - (spare / 2)),
            _ => cell + new string(' ', spare),
        };
    }
}
