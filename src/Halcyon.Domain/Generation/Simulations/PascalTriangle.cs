using System.Globalization;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// Pascal's triangle, drawn as centred numbers or, with a modulus, as a pattern of marks: <c>*</c> where the entry is not divisible by the
/// modulus. With modulus 2 that is the Sierpinski triangle.
/// </summary>
internal static class PascalTriangle
{
    /// <summary>The most rows when writing the numbers themselves (the largest entry then still fits in 64 bits).</summary>
    public const int MostNumberRows = 60;

    /// <summary>The most rows when drawing a modulus pattern.</summary>
    public const int MostPatternRows = 128;

    /// <summary>The smallest and largest modulus.</summary>
    public const int LeastModulus = 2, MostModulus = 1000;

    /// <summary>
    /// Draws the triangle.
    /// </summary>
    /// <param name="rows">How many rows: at least 1, and at most <see cref="MostNumberRows" /> (<see cref="MostPatternRows" /> with a modulus).</param>
    /// <param name="modulus">When given (from <see cref="LeastModulus" /> to <see cref="MostModulus" />), mark the entries not divisible by it instead of writing numbers.</param>
    /// <returns>One centred line per row, without trailing spaces.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rows" /> or <paramref name="modulus" /> is out of range.</exception>
    public static string Render(int rows, int? modulus)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rows, modulus is null ? MostNumberRows : MostPatternRows);
        if (modulus is < LeastModulus or > MostModulus)
        {
            throw new ArgumentOutOfRangeException(nameof(modulus), modulus, $"The modulus must be between {LeastModulus} and {MostModulus}.");
        }

        var entries = Entries(rows, modulus);
        var cells = entries.Select(row => row.Select(entry => modulus is null ? entry.ToString(CultureInfo.InvariantCulture) : (entry != 0 ? "*" : " ")).ToList()).ToList();
        // An odd cell width makes the step from one row to the next (cell + space) even, so rows centre exactly.
        var cellWidth = cells[^1].Max(cell => cell.Length) | 1;
        var lines = cells.Select(row => string.Join(' ', row.Select(cell => cell.PadLeft((cellWidth + cell.Length) / 2).PadRight(cellWidth)))).ToList();
        var width = lines.Max(line => line.Length);
        return string.Join('\n', lines.Select(line => (new string(' ', (width - line.Length) / 2) + line).TrimEnd()));
    }

    /// <summary>
    /// Computes the entries.
    /// </summary>
    /// <param name="rows">How many rows.</param>
    /// <param name="modulus">When given, every entry is reduced modulo it.</param>
    /// <returns>Row <c>n</c> holds the <c>n + 1</c> entries C(n, 0) to C(n, n).</returns>
    private static List<List<long>> Entries(int rows, int? modulus)
    {
        var result = new List<List<long>> { new() { 1 } };
        for (var row = 1; row < rows; row++)
        {
            var previous = result[^1];
            var next = new List<long> { 1 };
            for (var index = 1; index < row; index++)
            {
                var sum = previous[index - 1] + previous[index];
                next.Add(modulus is { } m ? sum % m : sum);
            }

            next.Add(1);
            result.Add(next);
        }

        return result;
    }
}
