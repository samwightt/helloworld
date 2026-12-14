namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The outcome of a chi-square test.</summary>
/// <param name="Observed">The counts that were observed.</param>
/// <param name="Expected">The counts expected if the null hypothesis held.</param>
/// <param name="ChiSquare">The chi-square statistic: the sum over cells of (observed - expected)² / expected.</param>
/// <param name="Degrees">The degrees of freedom.</param>
/// <param name="PValue">The upper-tail p-value.</param>
/// <param name="EffectSize">Cramér's V (association between two variables, 0 to 1) for a table, or Cohen's w for a single row of counts.</param>
/// <param name="SmallExpected">How many cells expect fewer than 5, which makes the approximation unreliable.</param>
internal sealed record ChiSquareResult(IReadOnlyList<IReadOnlyList<double>> Observed, IReadOnlyList<IReadOnlyList<double>> Expected, double ChiSquare, int Degrees, double PValue, double EffectSize, int SmallExpected);

/// <summary>Pearson's chi-square test: whether two categorical variables are independent (a table of counts) or whether counts fit a uniform spread (a single row or column).</summary>
internal static class ChiSquareTest
{
    /// <summary>The most rows or columns.</summary>
    public const int MostSize = 100;

    /// <summary>Reads a table of counts, one row per line, numbers separated by spaces or commas. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="FormatException">The table is empty, ragged, too large, or holds anything but non-negative numbers.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> Parse(string text)
    {
        var table = NumberTable.Parse(text, MostSize);
        if (table.Any(row => row.Any(v => v < 0)))
        {
            throw new FormatException("Counts cannot be negative.");
        }

        return table;
    }

    /// <summary>Tests a table of counts.</summary>
    /// <param name="table">At least two cells; with one row or one column the counts are tested against an even spread, otherwise rows against columns for independence.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The table is too small, ragged, or has an empty row or column.</exception>
    public static ChiSquareResult Test(IReadOnlyList<IReadOnlyList<double>> table)
    {
        if (table.Count == 0 || table[0].Count == 0 || table.Any(r => r.Count != table[0].Count) || table.Count * table[0].Count < 2)
        {
            throw new ArgumentException("Give a rectangular table of at least two counts.");
        }

        var rows = table.Count;
        var columns = table[0].Count;
        if (rows == 1 || columns == 1)
        {
            return Fit(rows == 1 ? table[0] : [.. table.Select(r => r[0])], rows == 1);
        }

        var rowTotals = table.Select(r => r.Sum()).ToArray();
        var columnTotals = Enumerable.Range(0, columns).Select(c => table.Sum(r => r[c])).ToArray();
        var total = rowTotals.Sum();
        if (rowTotals.Any(t => t == 0) || columnTotals.Any(t => t == 0))
        {
            throw new ArgumentException("A row or column that is all zero cannot be tested.");
        }

        var expected = table.Select((_, i) => (IReadOnlyList<double>)Enumerable.Range(0, columns).Select(j => rowTotals[i] * columnTotals[j] / total).ToList()).ToList();
        var chi = table.Select((row, i) => row.Select((observed, j) => (observed - expected[i][j]) * (observed - expected[i][j]) / expected[i][j]).Sum()).Sum();
        var degrees = (rows - 1) * (columns - 1);
        var v = Math.Sqrt(chi / (total * (Math.Min(rows, columns) - 1)));
        return new ChiSquareResult(table, expected, chi, degrees, TestDistributions.ChiSquareUpperTail(chi, degrees), v, expected.Sum(r => r.Count(e => e < 5)));
    }

    private static ChiSquareResult Fit(IReadOnlyList<double> counts, bool wasRow)
    {
        var total = counts.Sum();
        if (total <= 0)
        {
            throw new ArgumentException("The counts are all zero.");
        }

        var each = total / counts.Count;
        var chi = counts.Sum(c => (c - each) * (c - each) / each);
        var degrees = counts.Count - 1;
        IReadOnlyList<IReadOnlyList<double>> Shape(IEnumerable<double> values) => wasRow ? [[.. values]] : [.. values.Select(v => (IReadOnlyList<double>)[v])];
        return new ChiSquareResult(Shape(counts), Shape(counts.Select(_ => each)), chi, degrees, TestDistributions.ChiSquareUpperTail(chi, degrees), Math.Sqrt(chi / total), counts.Count(_ => each < 5));
    }
}
