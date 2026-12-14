using System.Globalization;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>The best way to pair rows with columns of a cost table.</summary>
/// <param name="Pairs">For each row, the column it is given, or <see langword="null" /> when there are more rows than columns and the row is left out.</param>
/// <param name="Total">The summed value of the pairs chosen.</param>
internal sealed record Assignment(IReadOnlyList<int?> Pairs, double Total);

/// <summary>The assignment problem: given a table of what it costs (or earns) to give each worker each job, pair them one-to-one for the lowest total cost (or the highest total gain), by the Hungarian algorithm in cubic time.</summary>
internal static class AssignmentProblem
{
    /// <summary>The most rows or columns.</summary>
    public const int MostSize = 300;

    /// <summary>Reads a table, one row per line, numbers separated by spaces or commas. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="FormatException">The table is empty, ragged, too large or holds something that is not a finite number.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rows = new List<IReadOnlyList<double>>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var words = raw.Split('#')[0].Split([' ', '\t', ',', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            var row = new List<double>();
            foreach (var word in words)
            {
                if (!double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
                {
                    throw new FormatException($"Line {number}: '{word}' is not a number.");
                }

                row.Add(value);
            }

            if (rows.Count > 0 && row.Count != rows[0].Count)
            {
                throw new FormatException($"Line {number}: expected {rows[0].Count} values like the first row, not {row.Count}.");
            }

            rows.Add(row);
        }

        if (rows.Count is 0 || rows.Count > MostSize || rows[0].Count > MostSize)
        {
            throw new FormatException($"Give a table of 1 to {MostSize} rows and columns.");
        }

        return rows;
    }

    /// <summary>Finds the best pairing.</summary>
    /// <param name="table">The costs, rows by columns, rectangular and not empty.</param>
    /// <param name="maximize">Whether to maximise the total instead of minimising it.</param>
    /// <returns>The pairing; with unequal sides, the smaller side is paired completely and the larger side's leftovers are left out.</returns>
    /// <exception cref="ArgumentException">The table is empty or ragged.</exception>
    public static Assignment Solve(IReadOnlyList<IReadOnlyList<double>> table, bool maximize = false)
    {
        if (table.Count == 0 || table[0].Count == 0 || table.Any(r => r.Count != table[0].Count))
        {
            throw new ArgumentException("The table must be rectangular and not empty.");
        }

        var rows = table.Count;
        var columns = table[0].Count;
        var transposed = rows > columns;
        var n = transposed ? columns : rows;
        var m = transposed ? rows : columns;
        double Cost(int i, int j) => (maximize ? -1 : 1) * (transposed ? table[j][i] : table[i][j]);

        // Hungarian algorithm with row and column potentials, over n rows (n <= m), 1-based.
        var u = new double[n + 1];
        var v = new double[m + 1];
        var match = new int[m + 1];
        var way = new int[m + 1];
        for (var i = 1; i <= n; i++)
        {
            match[0] = i;
            var j0 = 0;
            var minimum = Enumerable.Repeat(double.PositiveInfinity, m + 1).ToArray();
            var used = new bool[m + 1];
            do
            {
                used[j0] = true;
                var i0 = match[j0];
                var delta = double.PositiveInfinity;
                var j1 = 0;
                for (var j = 1; j <= m; j++)
                {
                    if (used[j])
                    {
                        continue;
                    }

                    var current = Cost(i0 - 1, j - 1) - u[i0] - v[j];
                    if (current < minimum[j])
                    {
                        minimum[j] = current;
                        way[j] = j0;
                    }

                    if (minimum[j] < delta)
                    {
                        delta = minimum[j];
                        j1 = j;
                    }
                }

                for (var j = 0; j <= m; j++)
                {
                    if (used[j])
                    {
                        u[match[j]] += delta;
                        v[j] -= delta;
                    }
                    else
                    {
                        minimum[j] -= delta;
                    }
                }

                j0 = j1;
            }
            while (match[j0] != 0);

            do
            {
                var j1 = way[j0];
                match[j0] = match[j1];
                j0 = j1;
            }
            while (j0 != 0);
        }

        var pairs = new int?[rows];
        for (var j = 1; j <= m; j++)
        {
            if (match[j] != 0)
            {
                if (transposed)
                {
                    pairs[j - 1] = match[j] - 1;
                }
                else
                {
                    pairs[match[j] - 1] = j - 1;
                }
            }
        }

        var total = pairs.Select((column, row) => column is { } c ? table[row][c] : 0).Sum();
        return new Assignment(pairs, total);
    }
}
