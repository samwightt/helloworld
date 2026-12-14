using System.Globalization;
using Halcyon.Domain.Calculation;

namespace Halcyon.Domain.Charts;

/// <summary>Plots one or more functions of <c>x</c>, written as arithmetic expressions such as <c>sin(x) * x</c>, onto a character grid with axes.</summary>
internal static class FunctionPlot
{
    /// <summary>The smallest plot side.</summary>
    public const int LeastSide = 10;

    /// <summary>The largest plot side.</summary>
    public const int MostSide = 200;

    /// <summary>The most functions on one plot (one mark each).</summary>
    public const int MostFunctions = 5;

    private const string Marks = "*o+x#";

    /// <summary>Draws the plot.</summary>
    /// <param name="expressions">The functions of <c>x</c>.</param>
    /// <param name="from">The left edge of <c>x</c>.</param>
    /// <param name="to">The right edge of <c>x</c>; greater than <paramref name="from" />.</param>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <param name="low">The bottom of <c>y</c>, or <see langword="null" /> to fit the data.</param>
    /// <param name="high">The top of <c>y</c>, or <see langword="null" /> to fit the data.</param>
    /// <returns>The grid lines (axes as <c>|</c>, <c>-</c> and <c>+</c>), then a line giving the ranges and one legend line per function.</returns>
    /// <exception cref="ArgumentException">There are no or too many functions, a range is empty, or a function cannot be evaluated anywhere in range.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A size is out of range.</exception>
    public static IReadOnlyList<string> Render(IReadOnlyList<string> expressions, double from, double to, int width, int height, double? low, double? high)
    {
        ArgumentNullException.ThrowIfNull(expressions);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        if (expressions.Count is 0 or > MostFunctions)
        {
            throw new ArgumentException($"Give 1 to {MostFunctions} functions.", nameof(expressions));
        }

        if (!(from < to) || !double.IsFinite(from) || !double.IsFinite(to))
        {
            throw new ArgumentException("The x range must run from a smaller to a larger number.", nameof(to));
        }

        var series = expressions.Select(expression => Sample(expression, from, to, width)).ToList();
        var values = series.SelectMany(samples => samples).Where(value => value is not null).Select(value => value!.Value).ToList();
        var bottom = low ?? (values.Count > 0 ? values.Min() : -1);
        var top = high ?? (values.Count > 0 ? values.Max() : 1);
        if (bottom >= top)
        {
            (bottom, top) = low is null && high is null ? (bottom - 1, top + 1) : throw new ArgumentException("The y range must run from a smaller to a larger number.", nameof(high));
        }

        var grid = Enumerable.Range(0, height).Select(_ => Enumerable.Repeat(' ', width).ToArray()).ToArray();
        var axisRow = RowOf(0, bottom, top, height);
        var axisColumn = (int)Math.Round(-from / (to - from) * (width - 1));
        for (var column = 0; column < width; column++)
        {
            if (axisRow is { } row)
            {
                grid[row][column] = '-';
            }
        }

        for (var row = 0; row < height; row++)
        {
            if (axisColumn >= 0 && axisColumn < width)
            {
                grid[row][axisColumn] = grid[row][axisColumn] == '-' ? '+' : '|';
            }
        }

        for (var index = 0; index < series.Count; index++)
        {
            for (var column = 0; column < width; column++)
            {
                if (series[index][column] is { } y && RowOf(y, bottom, top, height) is { } row)
                {
                    grid[row][column] = Marks[index];
                }
            }
        }

        var lines = grid.Select(row => new string(row).TrimEnd()).ToList();
        lines.Add(string.Create(CultureInfo.InvariantCulture, $"x from {from:0.###} to {to:0.###}, y from {bottom:0.###} to {top:0.###}"));
        lines.AddRange(expressions.Select((expression, index) => $"{Marks[index]} {expression}"));
        return lines;
    }

    private static int? RowOf(double y, double bottom, double top, int height)
    {
        var row = (int)Math.Round((top - y) / (top - bottom) * (height - 1));
        return row >= 0 && row < height ? row : null;
    }

    private static double?[] Sample(string expression, double from, double to, int width)
    {
        var samples = new double?[width];
        string? firstProblem = null;
        for (var column = 0; column < width; column++)
        {
            var x = from + (to - from) * column / (width - 1);
            try
            {
                samples[column] = ExpressionEvaluator.Evaluate(expression, new Dictionary<string, double> { ["x"] = x });
            }
            catch (FormatException failure)
            {
                firstProblem ??= failure.Message;
            }
        }

        return samples.Any(sample => sample is not null)
            ? samples
            : throw new ArgumentException($"'{expression}' cannot be evaluated anywhere in range: {firstProblem}");
    }
}
