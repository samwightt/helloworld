using System.Globalization;

namespace Halcyon.Domain.Text.Spirals;

/// <summary>Lays text out along a spiral that winds inwards from the top-left corner of a square grid.</summary>
internal static class TextSpiral
{
    /// <summary>Winds the visible characters of <paramref name="text" /> into a square spiral.</summary>
    /// <param name="text">The text; whitespace is skipped and accented letters stay whole.</param>
    /// <param name="clockwise"><see langword="true" /> to start by moving right, <see langword="false" /> to start by moving down.</param>
    /// <param name="fill">What fills the cells left over when the text does not fill the square.</param>
    /// <returns>The grid rows, each side the width of the smallest square that holds the text; empty when the text has no characters.</returns>
    public static IReadOnlyList<string> Wind(string text, bool clockwise, char fill)
    {
        var glyphs = Glyphs(text);
        if (glyphs.Count == 0)
        {
            return [];
        }

        var side = (int)Math.Ceiling(Math.Sqrt(glyphs.Count));
        var grid = new string?[side, side];
        (int Row, int Column)[] moves = clockwise ? [(0, 1), (1, 0), (0, -1), (-1, 0)] : [(1, 0), (0, 1), (-1, 0), (0, -1)];
        int row = 0, column = 0, heading = 0;
        foreach (var glyph in glyphs)
        {
            grid[row, column] = glyph;
            var (nextRow, nextColumn) = (row + moves[heading].Row, column + moves[heading].Column);
            if (nextRow < 0 || nextColumn < 0 || nextRow >= side || nextColumn >= side || grid[nextRow, nextColumn] is not null)
            {
                heading = (heading + 1) % 4;
                (nextRow, nextColumn) = (row + moves[heading].Row, column + moves[heading].Column);
            }

            (row, column) = (nextRow, nextColumn);
        }

        return Enumerable.Range(0, side)
            .Select(r => string.Concat(Enumerable.Range(0, side).Select(c => grid[r, c] ?? fill.ToString())))
            .ToList();
    }

    private static List<string> Glyphs(string text)
    {
        var glyphs = new List<string>();
        var elements = StringInfo.GetTextElementEnumerator(text);
        while (elements.MoveNext())
        {
            var element = (string)elements.Current;
            if (!string.IsNullOrWhiteSpace(element))
            {
                glyphs.Add(element);
            }
        }

        return glyphs;
    }
}
