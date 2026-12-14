using System.Text;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The abelian sandpile: grains piled on the middle of a square table topple outwards into symmetric fractal patterns.</summary>
internal static class Sandpile
{
    /// <summary>The smallest table side.</summary>
    public const int MinimumSize = 3;

    /// <summary>The largest table side.</summary>
    public const int MaximumSize = 81;

    /// <summary>The most grains that can be dropped.</summary>
    public const int MaximumGrains = 1_000_000;

    /// <summary>The number of characters a glyph set must have, one for each height from 0 to 3.</summary>
    public const int GlyphCount = 4;

    /// <summary>Drops grains on the centre cell and lets the pile settle.</summary>
    /// <param name="size">The side of the table, odd so there is a centre cell.</param>
    /// <param name="grains">How many grains to drop, at least 0.</param>
    /// <returns>The settled heights, each 0 to 3. A cell holding 4 or more topples, giving one grain to each neighbour; grains pushed off the edge are lost.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size" /> is outside the limits or even, or <paramref name="grains" /> is outside 0 to <see cref="MaximumGrains" />.</exception>
    public static int[,] Settle(int size, int grains)
    {
        if (size is < MinimumSize or > MaximumSize || size % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, $"The size must be an odd number from {MinimumSize} to {MaximumSize}.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(grains);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(grains, MaximumGrains);
        var heights = new int[size, size];
        var middle = size / 2;
        heights[middle, middle] = grains;
        var pending = new Stack<(int Row, int Column)>();
        if (grains >= 4)
        {
            pending.Push((middle, middle));
        }

        while (pending.Count > 0)
        {
            var (row, column) = pending.Pop();
            var spill = heights[row, column] / 4;
            if (spill == 0)
            {
                continue;
            }

            heights[row, column] -= spill * 4;
            foreach (var (nextRow, nextColumn) in new[] { (row - 1, column), (row + 1, column), (row, column - 1), (row, column + 1) })
            {
                if (nextRow < 0 || nextColumn < 0 || nextRow >= size || nextColumn >= size)
                {
                    continue;
                }

                heights[nextRow, nextColumn] += spill;
                if (heights[nextRow, nextColumn] >= 4)
                {
                    pending.Push((nextRow, nextColumn));
                }
            }
        }

        return heights;
    }

    /// <summary>Draws settled heights.</summary>
    /// <param name="heights">The heights, each 0 to 3.</param>
    /// <param name="glyphs">Exactly <see cref="GlyphCount" /> characters: the drawing of height 0, 1, 2 and 3.</param>
    /// <returns>One line per row, without trailing spaces, joined by new lines.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="glyphs" /> is not <see cref="GlyphCount" /> characters long.</exception>
    public static string Render(int[,] heights, string glyphs)
    {
        ArgumentNullException.ThrowIfNull(heights);
        ArgumentNullException.ThrowIfNull(glyphs);
        if (glyphs.Length != GlyphCount)
        {
            throw new ArgumentException($"Give exactly {GlyphCount} characters, one for each height from 0 to 3.", nameof(glyphs));
        }

        var rows = new List<string>();
        for (var row = 0; row < heights.GetLength(0); row++)
        {
            var line = new StringBuilder();
            for (var column = 0; column < heights.GetLength(1); column++)
            {
                line.Append(glyphs[Math.Clamp(heights[row, column], 0, GlyphCount - 1)]);
            }

            rows.Add(line.ToString().TrimEnd());
        }

        return string.Join('\n', rows);
    }
}
