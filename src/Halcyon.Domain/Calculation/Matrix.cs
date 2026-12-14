namespace Halcyon.Domain.Calculation;

/// <summary>A matrix of exact fractions with the usual operations; nothing is ever rounded.</summary>
internal sealed class Matrix
{
    /// <summary>The largest side accepted.</summary>
    public const int MaximumSide = 12;

    private readonly Fraction[,] _cells;

    private Matrix(Fraction[,] cells) => _cells = cells;

    /// <summary>Gets the number of rows.</summary>
    public int Rows => _cells.GetLength(0);

    /// <summary>Gets the number of columns.</summary>
    public int Columns => _cells.GetLength(1);

    /// <summary>Gets one entry.</summary>
    /// <param name="row">The zero-based row.</param>
    /// <param name="column">The zero-based column.</param>
    /// <returns>The entry.</returns>
    public Fraction this[int row, int column] => _cells[row, column];

    /// <summary>Reads a matrix.</summary>
    /// <param name="text">One row per line, entries separated by spaces or commas, each a whole number, decimal or ratio; blank lines are ignored.</param>
    /// <returns>The matrix.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">There are no rows, the rows differ in length, an entry is not a number, or the matrix is larger than <see cref="MaximumSide" /> by <see cref="MaximumSide" />.</exception>
    public static Matrix Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rows = text.Split('\n').Select(line => line.Split([' ', '\t', ',', '\r'], StringSplitOptions.RemoveEmptyEntries)).Where(row => row.Length > 0).ToArray();
        if (rows.Length == 0)
        {
            throw new FormatException("There is no matrix: give one row of numbers per line.");
        }

        if (rows.Any(row => row.Length != rows[0].Length))
        {
            throw new FormatException("The rows have different numbers of entries.");
        }

        if (rows.Length > MaximumSide || rows[0].Length > MaximumSide)
        {
            throw new FormatException($"A matrix may be at most {MaximumSide} by {MaximumSide}.");
        }

        var cells = new Fraction[rows.Length, rows[0].Length];
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[0].Length; column++)
            {
                cells[row, column] = Fraction.Parse(rows[row][column]);
            }
        }

        return new Matrix(cells);
    }

    /// <summary>Flips rows and columns.</summary>
    /// <returns>The transpose.</returns>
    public Matrix Transpose()
    {
        var cells = new Fraction[Columns, Rows];
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                cells[column, row] = _cells[row, column];
            }
        }

        return new Matrix(cells);
    }

    /// <summary>Multiplies this matrix by another.</summary>
    /// <param name="other">The right-hand matrix; its row count must equal this matrix's column count.</param>
    /// <returns>The product.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="other" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The shapes do not fit.</exception>
    public Matrix Multiply(Matrix other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Columns != other.Rows)
        {
            throw new ArgumentException($"A {Rows}x{Columns} matrix cannot be multiplied by a {other.Rows}x{other.Columns} one.");
        }

        var cells = new Fraction[Rows, other.Columns];
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < other.Columns; column++)
            {
                var sum = Fraction.Zero;
                for (var k = 0; k < Columns; k++)
                {
                    sum += _cells[row, k] * other._cells[k, column];
                }

                cells[row, column] = sum;
            }
        }

        return new Matrix(cells);
    }

    /// <summary>Raises a square matrix to a whole power.</summary>
    /// <param name="exponent">0 to 64 (0 gives the identity).</param>
    /// <returns>The power, by repeated squaring.</returns>
    /// <exception cref="InvalidOperationException">The matrix is not square.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="exponent" /> is out of range.</exception>
    public Matrix Power(int exponent)
    {
        RequireSquare();
        ArgumentOutOfRangeException.ThrowIfNegative(exponent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(exponent, 64);
        var result = Identity(Rows);
        var factor = this;
        for (var remaining = exponent; remaining > 0; remaining >>= 1)
        {
            if ((remaining & 1) == 1)
            {
                result = result.Multiply(factor);
            }

            factor = factor.Multiply(factor);
        }

        return result;
    }

    /// <summary>Finds the determinant.</summary>
    /// <returns>The determinant, by exact Gaussian elimination.</returns>
    /// <exception cref="InvalidOperationException">The matrix is not square.</exception>
    public Fraction Determinant()
    {
        RequireSquare();
        var work = (Fraction[,])_cells.Clone();
        var determinant = Fraction.One;
        for (var column = 0; column < Rows; column++)
        {
            var pivot = Enumerable.Range(column, Rows - column).FirstOrDefault(row => !work[row, column].IsZero, -1);
            if (pivot < 0)
            {
                return Fraction.Zero;
            }

            if (pivot != column)
            {
                SwapRows(work, pivot, column);
                determinant = -determinant;
            }

            determinant *= work[column, column];
            for (var row = column + 1; row < Rows; row++)
            {
                var factor = work[row, column] / work[column, column];
                for (var k = column; k < Rows; k++)
                {
                    work[row, k] -= factor * work[column, k];
                }
            }
        }

        return determinant;
    }

    /// <summary>Reduces the matrix to reduced row echelon form.</summary>
    /// <returns>The reduced matrix and its rank (the number of pivots).</returns>
    public (Matrix Reduced, int Rank) ReducedRowEchelon()
    {
        var work = (Fraction[,])_cells.Clone();
        var rank = 0;
        for (var column = 0; column < Columns && rank < Rows; column++)
        {
            var pivot = Enumerable.Range(rank, Rows - rank).FirstOrDefault(row => !work[row, column].IsZero, -1);
            if (pivot < 0)
            {
                continue;
            }

            SwapRows(work, pivot, rank);
            var scale = work[rank, column];
            for (var k = 0; k < Columns; k++)
            {
                work[rank, k] /= scale;
            }

            for (var row = 0; row < Rows; row++)
            {
                if (row != rank && !work[row, column].IsZero)
                {
                    var factor = work[row, column];
                    for (var k = 0; k < Columns; k++)
                    {
                        work[row, k] -= factor * work[rank, k];
                    }
                }
            }

            rank++;
        }

        return (new Matrix(work), rank);
    }

    /// <summary>Finds the inverse.</summary>
    /// <returns>The inverse matrix.</returns>
    /// <exception cref="InvalidOperationException">The matrix is not square, or is singular (its determinant is zero).</exception>
    public Matrix Inverse()
    {
        RequireSquare();
        var augmented = new Fraction[Rows, Rows * 2];
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Rows; column++)
            {
                augmented[row, column] = _cells[row, column];
                augmented[row, Rows + column] = row == column ? Fraction.One : Fraction.Zero;
            }
        }

        var (reduced, _) = new Matrix(augmented).ReducedRowEchelon();
        for (var row = 0; row < Rows; row++)
        {
            if (reduced[row, row] != Fraction.One || Enumerable.Range(0, Rows).Any(column => column != row && !reduced[row, column].IsZero))
            {
                throw new InvalidOperationException("The matrix is singular (its determinant is 0), so it has no inverse.");
            }
        }

        var cells = new Fraction[Rows, Rows];
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Rows; column++)
            {
                cells[row, column] = reduced[row, Rows + column];
            }
        }

        return new Matrix(cells);
    }

    /// <summary>Draws the matrix.</summary>
    /// <returns>One line per row, entries right-aligned in columns separated by two spaces.</returns>
    public IReadOnlyList<string> Render()
    {
        var widths = Enumerable.Range(0, Columns).Select(column => Enumerable.Range(0, Rows).Max(row => _cells[row, column].ToString().Length)).ToArray();
        return Enumerable.Range(0, Rows).Select(row => string.Join("  ", Enumerable.Range(0, Columns).Select(column => _cells[row, column].ToString().PadLeft(widths[column])))).ToArray();
    }

    private static Matrix Identity(int size)
    {
        var cells = new Fraction[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                cells[row, column] = row == column ? Fraction.One : Fraction.Zero;
            }
        }

        return new Matrix(cells);
    }

    private static void SwapRows(Fraction[,] cells, int first, int second)
    {
        if (first == second)
        {
            return;
        }

        for (var column = 0; column < cells.GetLength(1); column++)
        {
            (cells[first, column], cells[second, column]) = (cells[second, column], cells[first, column]);
        }
    }

    private void RequireSquare()
    {
        if (Rows != Columns)
        {
            throw new InvalidOperationException($"This needs a square matrix, but it is {Rows}x{Columns}.");
        }
    }
}
