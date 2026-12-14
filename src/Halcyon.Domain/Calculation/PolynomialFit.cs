using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Calculation;

/// <summary>A least-squares polynomial fitted to <c>(x, y)</c> points: linear regression for degree 1, curves for higher degrees.</summary>
internal sealed class PolynomialFit
{
    /// <summary>The highest degree that can be fitted.</summary>
    public const int MostDegree = 6;

    private PolynomialFit(double[] coefficients, double rSquared, double rootMeanSquareError, int points)
    {
        Coefficients = coefficients;
        RSquared = rSquared;
        RootMeanSquareError = rootMeanSquareError;
        Points = points;
    }

    /// <summary>Gets the coefficients from the constant term upwards (<c>c0 + c1 x + c2 x^2 ...</c>).</summary>
    public IReadOnlyList<double> Coefficients { get; }

    /// <summary>Gets the coefficient of determination: 1 for a perfect fit, near 0 for no better than the mean.</summary>
    public double RSquared { get; }

    /// <summary>Gets the root-mean-square error of the fit.</summary>
    public double RootMeanSquareError { get; }

    /// <summary>Gets how many points were fitted.</summary>
    public int Points { get; }

    /// <summary>Reads points.</summary>
    /// <param name="text">One point per line: two numbers separated by spaces, commas, semicolons or tabs; blank lines and <c>#</c> comments are skipped.</param>
    /// <returns>The points in order.</returns>
    /// <exception cref="FormatException">A line is not two numbers.</exception>
    public static IReadOnlyList<(double X, double Y)> ParsePoints(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var points = new List<(double, double)>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Split('#')[0];
            var words = line.Split([' ', '\t', ',', ';', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            if (words.Length != 2
                || !double.TryParse(words[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                || !double.TryParse(words[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
                || !double.IsFinite(x) || !double.IsFinite(y))
            {
                throw new FormatException($"Line {number}: expected two numbers, 'x y'.");
            }

            points.Add((x, y));
        }

        return points;
    }

    /// <summary>Fits a polynomial by solving the normal equations with partial-pivot elimination.</summary>
    /// <param name="points">The points.</param>
    /// <param name="degree">The degree, 1 to <see cref="MostDegree" />.</param>
    /// <returns>The fit.</returns>
    /// <exception cref="ArgumentException">There are not more points than the degree, the degree is out of range, or the points cannot determine the curve (such as all having the same x).</exception>
    public static PolynomialFit Fit(IReadOnlyList<(double X, double Y)> points, int degree)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (degree is < 1 or > MostDegree)
        {
            throw new ArgumentException($"The degree must be 1 to {MostDegree}.", nameof(degree));
        }

        if (points.Count <= degree)
        {
            throw new ArgumentException($"A degree {degree} fit needs at least {degree + 1} points.", nameof(points));
        }

        var size = degree + 1;
        var matrix = new double[size, size + 1];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                matrix[row, column] = points.Sum(point => Math.Pow(point.X, row + column));
            }

            matrix[row, size] = points.Sum(point => point.Y * Math.Pow(point.X, row));
        }

        var coefficients = Solve(matrix, size);
        var mean = points.Average(point => point.Y);
        var residual = points.Sum(point => Math.Pow(point.Y - Evaluate(coefficients, point.X), 2));
        var total = points.Sum(point => Math.Pow(point.Y - mean, 2));
        var error = Math.Sqrt(residual / points.Count);
        var negligible = 1e-9 * Math.Max(1, points.Max(point => Math.Abs(point.Y)));
        return new PolynomialFit(coefficients, total == 0 ? 1 : 1 - residual / total, error < negligible ? 0 : error, points.Count);
    }

    /// <summary>Evaluates the fitted polynomial.</summary>
    /// <param name="x">The input.</param>
    /// <returns>The predicted y.</returns>
    public double Predict(double x) => Evaluate([.. Coefficients], x);

    /// <summary>Writes the polynomial as an equation.</summary>
    /// <param name="digits">Significant digits for each coefficient.</param>
    /// <returns>For example <c>y = 2x^2 - 3x + 1</c>.</returns>
    public string Equation(int digits)
    {
        var text = new StringBuilder("y =");
        var wrote = false;
        for (var power = Coefficients.Count - 1; power >= 0; power--)
        {
            var value = Coefficients[power];
            var shown = Math.Abs(value).ToString("G" + digits, CultureInfo.InvariantCulture);
            if (double.Parse(shown, CultureInfo.InvariantCulture) == 0 && (wrote || power > 0))
            {
                continue;
            }

            var term = power == 0 ? shown : (shown == "1" ? string.Empty : shown) + (power == 1 ? "x" : $"x^{power}");
            text.Append(wrote ? (value < 0 ? " - " : " + ") : (value < 0 ? " -" : " ")).Append(term);
            wrote = true;
        }

        return wrote ? text.ToString() : "y = 0";
    }

    /// <summary>Describes the fit in two lines.</summary>
    /// <param name="digits">Significant digits for each number.</param>
    /// <returns>The <see cref="Equation" />, then <c>R² = …, rmse = …, N points</c>.</returns>
    public IReadOnlyList<string> Describe(int digits)
    {
        string Show(double value) => value.ToString("G" + digits, CultureInfo.InvariantCulture);
        return [Equation(digits), $"R² = {Show(RSquared)}, rmse = {Show(RootMeanSquareError)}, {Points} points"];
    }

    private static double Evaluate(double[] coefficients, double x)
    {
        var result = 0.0;
        for (var power = coefficients.Length - 1; power >= 0; power--)
        {
            result = result * x + coefficients[power];
        }

        return result;
    }

    private static double[] Solve(double[,] matrix, int size)
    {
        for (var column = 0; column < size; column++)
        {
            var pivot = Enumerable.Range(column, size - column).MaxBy(row => Math.Abs(matrix[row, column]));
            if (Math.Abs(matrix[pivot, column]) < 1e-12)
            {
                throw new ArgumentException("The points cannot determine the curve (are the x values all the same?).");
            }

            for (var k = 0; k <= size; k++)
            {
                (matrix[column, k], matrix[pivot, k]) = (matrix[pivot, k], matrix[column, k]);
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = matrix[row, column] / matrix[column, column];
                for (var k = column; k <= size; k++)
                {
                    matrix[row, k] -= factor * matrix[column, k];
                }
            }
        }

        return [.. Enumerable.Range(0, size).Select(row => matrix[row, size] / matrix[row, row])];
    }
}
