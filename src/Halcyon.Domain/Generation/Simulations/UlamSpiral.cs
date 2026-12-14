using System.Text;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The Ulam spiral: whole numbers written in a square spiral from the centre, with the primes picked out, which line up in surprising diagonals.</summary>
internal static class UlamSpiral
{
    /// <summary>The smallest side length drawn.</summary>
    public const int LeastSize = 3;

    /// <summary>The largest side length drawn.</summary>
    public const int MostSize = 99;

    /// <summary>The largest starting number accepted, which keeps every number in the grid inside the primality test's range.</summary>
    public const long MostStart = 1_000_000_000_000_000_000;

    /// <summary>Lays the numbers out as a spiral: the start number in the middle, then right, up, left, down in ever longer runs.</summary>
    /// <param name="size">The side length, <see cref="LeastSize" /> to <see cref="MostSize" />.</param>
    /// <param name="start">The number in the centre, 1 to <see cref="MostStart" />.</param>
    /// <returns>The grid indexed row (top first) then column, holding each cell's number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static long[,] Layout(int size, long start = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, LeastSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MostSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(start, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(start, MostStart);
        var grid = new long[size, size];
        int row = size / 2, column = (size - 1) / 2, run = 1, direction = 0;
        int[] rowStep = [0, -1, 0, 1], columnStep = [1, 0, -1, 0];
        var number = start;
        grid[row, column] = number++;
        while (number < start + ((long)size * size))
        {
            for (var leg = 0; leg < 2 && number < start + ((long)size * size); leg++, direction = (direction + 1) % 4)
            {
                for (var step = 0; step < run && number < start + ((long)size * size); step++)
                {
                    (row, column) = (row + rowStep[direction], column + columnStep[direction]);
                    if (row >= 0 && row < size && column >= 0 && column < size)
                    {
                        grid[row, column] = number;
                    }

                    number++;
                }
            }

            run++;
        }

        return grid;
    }

    /// <summary>Draws a spiral with primes marked.</summary>
    /// <param name="size">The side length.</param>
    /// <param name="start">The number in the centre.</param>
    /// <param name="prime">The character for a prime.</param>
    /// <param name="other">The character for every other number.</param>
    /// <returns>One line per row, with a space between cells so squares look square.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static IReadOnlyList<string> Render(int size, long start, char prime, char other)
    {
        var grid = Layout(size, start);
        var lines = new List<string>();
        for (var row = 0; row < size; row++)
        {
            var line = new StringBuilder();
            for (var column = 0; column < size; column++)
            {
                line.Append(column > 0 ? " " : string.Empty).Append(PrimeTest.IsPrime(grid[row, column]) ? prime : other);
            }

            lines.Add(line.ToString());
        }

        return lines;
    }
}
