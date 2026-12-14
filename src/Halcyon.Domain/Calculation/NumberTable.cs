using System.Globalization;

namespace Halcyon.Domain.Calculation;

/// <summary>Reads a rectangular table of numbers, the input format shared by the tools that take a matrix of values.</summary>
internal static class NumberTable
{
    /// <summary>Reads a table, one row per line, numbers separated by spaces, tabs or commas. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <param name="mostSize">The most rows, and the most columns, to accept.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The table is empty, ragged, larger than <paramref name="mostSize" />, or holds something that is not a finite number.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> Parse(string text, int mostSize)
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

        if (rows.Count is 0 || rows.Count > mostSize || rows[0].Count > mostSize)
        {
            throw new FormatException($"Give a table of 1 to {mostSize} rows and columns.");
        }

        return rows;
    }
}
