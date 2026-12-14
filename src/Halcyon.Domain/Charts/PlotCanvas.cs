namespace Halcyon.Domain.Charts;

/// <summary>A character grid mapped onto a rectangle of the plane, on which points and axes can be drawn.</summary>
internal sealed class PlotCanvas
{
    private readonly char[][] grid;
    private readonly double left;
    private readonly double right;
    private readonly double bottom;
    private readonly double top;

    /// <summary>Creates a blank canvas.</summary>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <param name="left">The x at the first column.</param>
    /// <param name="right">The x at the last column (greater than <paramref name="left" />).</param>
    /// <param name="bottom">The y at the last row.</param>
    /// <param name="top">The y at the first row (greater than <paramref name="bottom" />).</param>
    public PlotCanvas(int width, int height, double left, double right, double bottom, double top)
    {
        grid = [.. Enumerable.Range(0, height).Select(_ => Enumerable.Repeat(' ', width).ToArray())];
        (this.left, this.right, this.bottom, this.top) = (left, right, bottom, top);
    }

    /// <summary>Creates a blank canvas just large enough to hold a set of points; a set with no extent along an axis is given one unit either side.</summary>
    /// <param name="points">The points, not empty.</param>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <returns>The canvas.</returns>
    public static PlotCanvas Fitting(IReadOnlyList<(double X, double Y)> points, int width, int height)
    {
        var (left, right) = Extent(points.Min(p => p.X), points.Max(p => p.X));
        var (bottom, top) = Extent(points.Min(p => p.Y), points.Max(p => p.Y));
        return new PlotCanvas(width, height, left, right, bottom, top);
    }

    /// <summary>Gets the columns.</summary>
    public int Width => grid[0].Length;

    /// <summary>Gets the rows.</summary>
    public int Height => grid.Length;

    /// <summary>Gets the column of an x value, or <see langword="null" /> when it is off the canvas.</summary>
    /// <param name="x">The x value.</param>
    /// <returns>The column index.</returns>
    public int? ColumnOf(double x)
    {
        var column = (int)Math.Round((x - left) / (right - left) * (Width - 1));
        return column >= 0 && column < Width ? column : null;
    }

    /// <summary>Gets the row of a y value, or <see langword="null" /> when it is off the canvas.</summary>
    /// <param name="y">The y value.</param>
    /// <returns>The row index.</returns>
    public int? RowOf(double y)
    {
        var row = (int)Math.Round((top - y) / (top - bottom) * (Height - 1));
        return row >= 0 && row < Height ? row : null;
    }

    /// <summary>Draws the axes through the origin where it is in range: <c>|</c>, <c>-</c> and <c>+</c> where they cross.</summary>
    public void DrawAxes()
    {
        var row = RowOf(0);
        var column = ColumnOf(0);
        if (row is { } horizontal)
        {
            Array.Fill(grid[horizontal], '-');
        }

        if (column is { } vertical)
        {
            for (var y = 0; y < Height; y++)
            {
                grid[y][vertical] = grid[y][vertical] == '-' ? '+' : '|';
            }
        }
    }

    /// <summary>Marks a point; points off the canvas are ignored.</summary>
    /// <param name="x">The x value.</param>
    /// <param name="y">The y value.</param>
    /// <param name="mark">The character to draw.</param>
    public void Put(double x, double y, char mark)
    {
        if (ColumnOf(x) is { } column && RowOf(y) is { } row)
        {
            grid[row][column] = mark;
        }
    }

    /// <summary>Reads the character at a point.</summary>
    /// <param name="x">The x value.</param>
    /// <param name="y">The y value.</param>
    /// <returns>The character, or a space when the point is off the canvas.</returns>
    public char CharAt(double x, double y) => ColumnOf(x) is { } column && RowOf(y) is { } row ? grid[row][column] : ' ';

    /// <summary>Marks a point in a given column (for function plots, whose x values are exactly the columns).</summary>
    /// <param name="column">The column.</param>
    /// <param name="y">The y value.</param>
    /// <param name="mark">The character to draw.</param>
    public void PutInColumn(int column, double y, char mark)
    {
        if (RowOf(y) is { } row)
        {
            grid[row][column] = mark;
        }
    }

    /// <summary>Gets the picture.</summary>
    /// <returns>One line per row, trailing spaces trimmed.</returns>
    public IReadOnlyList<string> Lines() => [.. grid.Select(row => new string(row).TrimEnd())];

    private static (double Low, double High) Extent(double low, double high) => low < high ? (low, high) : (low - 1, high + 1);
}
