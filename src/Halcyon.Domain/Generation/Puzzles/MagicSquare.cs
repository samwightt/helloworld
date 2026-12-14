using System.Globalization;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>Builds normal magic squares (1 to n² with every row, column and diagonal summing to the same number) by the classic constructions.</summary>
internal static class MagicSquare
{
    /// <summary>The smallest order built (no 2×2 magic square exists).</summary>
    public const int LeastOrder = 3;

    /// <summary>The largest order built.</summary>
    public const int MostOrder = 31;

    /// <summary>Gets the number every line of a normal magic square of an order adds up to.</summary>
    /// <param name="order">The side length.</param>
    /// <returns><c>n (n² + 1) / 2</c>.</returns>
    public static int Constant(int order) => order * ((order * order) + 1) / 2;

    /// <summary>Builds a magic square: the Siamese method for odd orders, the complement pattern for multiples of four, and Strachey's method for the rest.</summary>
    /// <param name="order"><see cref="LeastOrder" /> to <see cref="MostOrder" />.</param>
    /// <returns>The square, indexed row then column.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="order" /> is out of range.</exception>
    public static int[,] Build(int order)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order, LeastOrder);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(order, MostOrder);
        return order % 2 == 1 ? Odd(order) : order % 4 == 0 ? DoublyEven(order) : SinglyEven(order);
    }

    /// <summary>Checks that a square holds 1 to n² once each and that every row, column and both diagonals add up to the magic constant.</summary>
    /// <param name="square">A square grid.</param>
    /// <returns><see langword="true" /> when it is a normal magic square.</returns>
    public static bool IsMagic(int[,] square)
    {
        ArgumentNullException.ThrowIfNull(square);
        var order = square.GetLength(0);
        if (order < 1 || square.GetLength(1) != order || square.Cast<int>().Order().SequenceEqual(Enumerable.Range(1, order * order)) is false)
        {
            return false;
        }

        var target = Constant(order);
        return Enumerable.Range(0, order).All(index => Sum(order, step => square[index, step]) == target && Sum(order, step => square[step, index]) == target)
            && Sum(order, step => square[step, step]) == target
            && Sum(order, step => square[step, order - 1 - step]) == target;
    }

    /// <summary>Draws a square as right-aligned columns.</summary>
    /// <param name="square">A square grid.</param>
    /// <returns>One line per row.</returns>
    public static IReadOnlyList<string> Render(int[,] square)
    {
        ArgumentNullException.ThrowIfNull(square);
        var order = square.GetLength(0);
        var width = (order * order).ToString(CultureInfo.InvariantCulture).Length;
        return [.. Enumerable.Range(0, order).Select(row => string.Join(' ', Enumerable.Range(0, order).Select(column => square[row, column].ToString(CultureInfo.InvariantCulture).PadLeft(width))))];
    }

    private static int Sum(int order, Func<int, int> cell) => Enumerable.Range(0, order).Sum(cell);

    private static int[,] Odd(int order)
    {
        var square = new int[order, order];
        var (row, column) = (0, order / 2);
        for (var value = 1; value <= order * order; value++)
        {
            square[row, column] = value;
            var (nextRow, nextColumn) = ((row - 1 + order) % order, (column + 1) % order);
            if (square[nextRow, nextColumn] != 0)
            {
                (nextRow, nextColumn) = ((row + 1) % order, column);
            }

            (row, column) = (nextRow, nextColumn);
        }

        return square;
    }

    private static int[,] DoublyEven(int order)
    {
        var square = new int[order, order];
        for (var row = 0; row < order; row++)
        {
            for (var column = 0; column < order; column++)
            {
                var value = (row * order) + column + 1;
                var (r, c) = (row % 4, column % 4);
                square[row, column] = r == c || r + c == 3 ? (order * order) + 1 - value : value;
            }
        }

        return square;
    }

    private static int[,] SinglyEven(int order)
    {
        var half = order / 2;
        var small = Odd(half);
        var cells = half * half;
        var square = new int[order, order];
        for (var row = 0; row < half; row++)
        {
            for (var column = 0; column < half; column++)
            {
                square[row, column] = small[row, column];
                square[row, column + half] = small[row, column] + (2 * cells);
                square[row + half, column] = small[row, column] + (3 * cells);
                square[row + half, column + half] = small[row, column] + cells;
            }
        }

        var swapLeft = (order - 2) / 4;
        for (var row = 0; row < half; row++)
        {
            for (var column = 0; column < order; column++)
            {
                var swap = column < swapLeft || column >= order - swapLeft + 1;
                if (row == half / 2 && column < half)
                {
                    swap = column >= 1 && column <= swapLeft;
                }

                if (swap)
                {
                    (square[row, column], square[row + half, column]) = (square[row + half, column], square[row, column]);
                }
            }
        }

        return square;
    }
}
