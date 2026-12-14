using System.Globalization;

namespace Halcyon.Domain.Text.Grids;

/// <summary>Treats text as a rectangular block of characters (short lines padded with spaces) that can be flipped and turned.</summary>
internal static class TextGrid
{
    /// <summary>Flips and then turns a block of text.</summary>
    /// <param name="text">The block; its lines are padded with spaces to the longest, and one trailing line break is ignored.</param>
    /// <param name="quarterTurns">How many quarter turns clockwise to rotate by; any integer, taken modulo 4.</param>
    /// <param name="flipHorizontal">Mirror each line left to right (done before turning).</param>
    /// <param name="flipVertical">Reverse the order of the lines (done before turning).</param>
    /// <returns>The resulting lines with trailing spaces removed; empty when the text is empty.</returns>
    public static IReadOnlyList<string> Transform(string text, int quarterTurns, bool flipHorizontal, bool flipVertical)
    {
        var lines = text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        var rows = lines.Select(Glyphs).ToList();
        var width = rows.Max(row => row.Count);
        if (width == 0)
        {
            return [];
        }

        var grid = rows.Select(row => row.Concat(Enumerable.Repeat(" ", width - row.Count)).ToArray()).ToArray();
        if (flipHorizontal)
        {
            grid = grid.Select(row => row.Reverse().ToArray()).ToArray();
        }

        if (flipVertical)
        {
            grid = grid.Reverse().ToArray();
        }

        for (var turn = 0; turn < ((quarterTurns % 4) + 4) % 4; turn++)
        {
            grid = TurnClockwise(grid);
        }

        return grid.Select(row => string.Concat(row).TrimEnd()).ToList();
    }

    private static string[][] TurnClockwise(string[][] grid)
    {
        var height = grid.Length;
        var width = grid[0].Length;
        return Enumerable.Range(0, width)
            .Select(row => Enumerable.Range(0, height).Select(column => grid[height - 1 - column][row]).ToArray())
            .ToArray();
    }

    private static List<string> Glyphs(string line)
    {
        var glyphs = new List<string>();
        var elements = StringInfo.GetTextElementEnumerator(line);
        while (elements.MoveNext())
        {
            glyphs.Add((string)elements.Current);
        }

        return glyphs;
    }
}
