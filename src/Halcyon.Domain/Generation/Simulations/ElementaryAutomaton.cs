namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// A one-dimensional cellular automaton: a row of cells, each on or off, where every generation a cell's next state depends only on itself and its
/// two neighbours, according to one of the 256 "Wolfram rules" (rule 30 is chaotic, rule 90 draws Sierpinski triangles, rule 110 is Turing-complete).
/// The row wraps around at its ends.
/// </summary>
internal static class ElementaryAutomaton
{
    /// <summary>The smallest and largest row width, in cells.</summary>
    public const int LeastWidth = 5, MostWidth = 200;

    /// <summary>The most generations that can be run.</summary>
    public const int MostGenerations = 200;

    /// <summary>The highest rule number.</summary>
    public const int MostRule = 255;

    /// <summary>Runs an automaton.</summary>
    /// <param name="rule">The Wolfram rule number, 0 to <see cref="MostRule" />: bit <c>n</c> of it is the next state for the neighbourhood whose left, centre and right cells read as the binary number <c>n</c>.</param>
    /// <param name="width">The number of cells in a row, from <see cref="LeastWidth" /> to <see cref="MostWidth" />.</param>
    /// <param name="generations">How many rows to produce, from 1 to <see cref="MostGenerations" />; the first is the starting row.</param>
    /// <param name="random">When given, each starting cell is on with probability one half; when <see langword="null" />, only the middle cell starts on.</param>
    /// <returns>The rows, one per generation, each <paramref name="width" /> long, with <see langword="true" /> for a cell that is on.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its range.</exception>
    public static IReadOnlyList<bool[]> Run(int rule, int width, int generations, Random? random)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rule);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rule, MostRule);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastWidth);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostWidth);
        ArgumentOutOfRangeException.ThrowIfLessThan(generations, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(generations, MostGenerations);
        var row = new bool[width];
        if (random is null)
        {
            row[width / 2] = true;
        }
        else
        {
            for (var cell = 0; cell < width; cell++)
            {
                row[cell] = random.Next(2) == 1;
            }
        }

        var rows = new List<bool[]> { row };
        for (var generation = 1; generation < generations; generation++)
        {
            rows.Add(Next(rows[^1], rule));
        }

        return rows;
    }

    /// <summary>Draws rows as text.</summary>
    /// <param name="rows">The rows from <see cref="Run" />.</param>
    /// <param name="on">The character for a cell that is on.</param>
    /// <param name="off">The character for a cell that is off.</param>
    /// <returns>One line per row, joined by <c>\n</c>.</returns>
    public static string Render(IReadOnlyList<bool[]> rows, char on, char off) =>
        string.Join('\n', rows.Select(row => new string(row.Select(cell => cell ? on : off).ToArray())));

    private static bool[] Next(bool[] row, int rule)
    {
        var next = new bool[row.Length];
        for (var cell = 0; cell < row.Length; cell++)
        {
            var left = row[(cell + row.Length - 1) % row.Length] ? 4 : 0;
            var centre = row[cell] ? 2 : 0;
            var right = row[(cell + 1) % row.Length] ? 1 : 0;
            next[cell] = (rule >> (left + centre + right) & 1) == 1;
        }

        return next;
    }
}
