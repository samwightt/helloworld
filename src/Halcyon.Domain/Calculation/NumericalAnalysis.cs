namespace Halcyon.Domain.Calculation;

/// <summary>Numerical calculus for a function of <c>x</c> written as an arithmetic expression: roots, definite integrals, derivatives and extrema.</summary>
internal static class NumericalAnalysis
{
    /// <summary>How many sample points root finding uses to look for sign changes.</summary>
    public const int RootSamples = 4000;

    /// <summary>Turns an expression of <c>x</c> into a function.</summary>
    /// <param name="expression">The expression, as understood by <see cref="ExpressionEvaluator" />.</param>
    /// <returns>A function that evaluates the expression; it throws <see cref="FormatException" /> where the expression is undefined.</returns>
    /// <exception cref="FormatException">The expression is malformed (checked at <c>x = 1</c> unless that point is outside its domain).</exception>
    public static Func<double, double> FunctionOf(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        double At(double x) => ExpressionEvaluator.Evaluate(expression, new Dictionary<string, double> { ["x"] = x });
        try
        {
            _ = At(1);
        }
        catch (FormatException failure) when (failure.Message.Contains("unknown", StringComparison.Ordinal) || failure.Message.Contains("unexpected", StringComparison.Ordinal) || failure.Message.Contains("ends too soon", StringComparison.Ordinal))
        {
            throw;
        }
        catch (FormatException)
        {
            // Defined elsewhere: accept it.
        }

        return At;
    }

    /// <summary>Finds every root in an interval: each zero and each sign change between neighbouring samples, refined by bisection.</summary>
    /// <param name="f">The function.</param>
    /// <param name="from">The left end.</param>
    /// <param name="to">The right end (greater than <paramref name="from" />).</param>
    /// <returns>The roots in increasing order; touching roots without a sign change (such as the double root of <c>x^2</c>) are found only when a sample lands on them.</returns>
    /// <exception cref="ArgumentException">The interval is empty.</exception>
    public static IReadOnlyList<double> Roots(Func<double, double> f, double from, double to)
    {
        ArgumentNullException.ThrowIfNull(f);
        CheckInterval(from, to);
        var roots = new List<double>();
        var step = (to - from) / RootSamples;
        double? previousX = null;
        double previousY = double.NaN;
        for (var i = 0; i <= RootSamples; i++)
        {
            var x = i == RootSamples ? to : from + i * step;
            var y = Safe(f, x);
            if (y == 0)
            {
                roots.Add(x);
            }
            else if (previousX is { } left && !double.IsNaN(previousY) && !double.IsNaN(y) && previousY != 0 && Math.Sign(previousY) != Math.Sign(y) && Math.Abs(previousY - y) < 1e12)
            {
                roots.Add(Bisect(f, left, x, previousY));
            }

            (previousX, previousY) = (x, y);
        }

        return [.. roots.Distinct().OrderBy(root => root)];
    }

    /// <summary>Integrates over an interval with adaptive Simpson's rule.</summary>
    /// <param name="f">The function.</param>
    /// <param name="from">The lower limit.</param>
    /// <param name="to">The upper limit (greater than <paramref name="from" />).</param>
    /// <returns>The definite integral, accurate to about 1e-10 for well-behaved functions.</returns>
    /// <exception cref="ArgumentException">The interval is empty.</exception>
    /// <exception cref="FormatException">The function is undefined at a point the rule needs.</exception>
    public static double Integral(Func<double, double> f, double from, double to)
    {
        ArgumentNullException.ThrowIfNull(f);
        CheckInterval(from, to);
        var middle = (from + to) / 2;
        var (fa, fm, fb) = (f(from), f(middle), f(to));
        var whole = (to - from) / 6 * (fa + 4 * fm + fb);
        return Simpson(f, from, to, fa, fm, fb, whole, 1e-10, 40);
    }

    /// <summary>Estimates the derivative at a point by Richardson-extrapolated central differences.</summary>
    /// <param name="f">The function.</param>
    /// <param name="x">The point.</param>
    /// <returns>The slope, accurate to roughly 1e-9 for smooth functions.</returns>
    /// <exception cref="FormatException">The function is undefined near the point.</exception>
    public static double Derivative(Func<double, double> f, double x)
    {
        ArgumentNullException.ThrowIfNull(f);
        double Central(double h) => (f(x + h) - f(x - h)) / (2 * h);
        var h0 = 1e-2 * Math.Max(1, Math.Abs(x));
        var d = new double[3, 3];
        for (var i = 0; i < 3; i++)
        {
            d[i, 0] = Central(h0 / Math.Pow(2, i));
            for (var j = 1; j <= i; j++)
            {
                d[i, j] = d[i, j - 1] + (d[i, j - 1] - d[i - 1, j - 1]) / (Math.Pow(4, j) - 1);
            }
        }

        return d[2, 2];
    }

    /// <summary>Finds a local minimum or maximum in an interval by golden-section search (exact for functions with one extremum there).</summary>
    /// <param name="f">The function.</param>
    /// <param name="from">The left end.</param>
    /// <param name="to">The right end (greater than <paramref name="from" />).</param>
    /// <param name="maximize">Look for a maximum instead of a minimum.</param>
    /// <returns>The position and the function's value there.</returns>
    /// <exception cref="ArgumentException">The interval is empty.</exception>
    /// <exception cref="FormatException">The function is undefined at a point the search visits.</exception>
    public static (double X, double Value) Extremum(Func<double, double> f, double from, double to, bool maximize)
    {
        ArgumentNullException.ThrowIfNull(f);
        CheckInterval(from, to);
        double Score(double x) => maximize ? -f(x) : f(x);
        var ratio = (Math.Sqrt(5) - 1) / 2;
        var (a, b) = (from, to);
        var (c, d) = (b - ratio * (b - a), a + ratio * (b - a));
        var (fc, fd) = (Score(c), Score(d));
        for (var i = 0; i < 200 && b - a > 1e-12 * Math.Max(1, Math.Abs(a)); i++)
        {
            if (fc < fd)
            {
                (b, d, fd) = (d, c, fc);
                c = b - ratio * (b - a);
                fc = Score(c);
            }
            else
            {
                (a, c, fc) = (c, d, fd);
                d = a + ratio * (b - a);
                fd = Score(d);
            }
        }

        var x = (a + b) / 2;
        return (x, f(x));
    }

    private static double Simpson(Func<double, double> f, double a, double b, double fa, double fm, double fb, double whole, double tolerance, int depth)
    {
        var m = (a + b) / 2;
        var (lm, rm) = ((a + m) / 2, (m + b) / 2);
        var (flm, frm) = (f(lm), f(rm));
        var left = (m - a) / 6 * (fa + 4 * flm + fm);
        var right = (b - m) / 6 * (fm + 4 * frm + fb);
        var delta = left + right - whole;
        return depth <= 0 || Math.Abs(delta) <= 15 * tolerance
            ? left + right + delta / 15
            : Simpson(f, a, m, fa, flm, fm, left, tolerance / 2, depth - 1) + Simpson(f, m, b, fm, frm, fb, right, tolerance / 2, depth - 1);
    }

    private static double Bisect(Func<double, double> f, double left, double right, double leftValue)
    {
        for (var i = 0; i < 200 && right - left > 1e-15 * Math.Max(1, Math.Abs(left)); i++)
        {
            var middle = (left + right) / 2;
            var value = Safe(f, middle);
            if (value == 0 || double.IsNaN(value))
            {
                return middle;
            }

            if (Math.Sign(value) == Math.Sign(leftValue))
            {
                left = middle;
            }
            else
            {
                right = middle;
            }
        }

        return (left + right) / 2;
    }

    private static double Safe(Func<double, double> f, double x)
    {
        try
        {
            return f(x);
        }
        catch (FormatException)
        {
            return double.NaN;
        }
    }

    private static void CheckInterval(double from, double to)
    {
        if (!(from < to) || !double.IsFinite(from) || !double.IsFinite(to))
        {
            throw new ArgumentException("The range must run from a smaller to a larger number.");
        }
    }
}
