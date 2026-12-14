namespace Halcyon.Domain.Calculation;

/// <summary>The numerical methods for solving <c>dy/dx = f(x, y)</c>.</summary>
internal enum OdeMethod
{
    /// <summary>Euler's method: first order, one slope per step.</summary>
    Euler,

    /// <summary>Heun's method (improved Euler): second order, two slopes per step.</summary>
    Heun,

    /// <summary>The classic fourth-order Runge-Kutta method: four slopes per step.</summary>
    Rk4,
}

/// <summary>Solves first-order ordinary differential equations <c>dy/dx = f(x, y)</c>, with <c>f</c> written as an arithmetic expression in <c>x</c> and <c>y</c>.</summary>
internal static class OdeSolver
{
    /// <summary>The most steps a solution may take.</summary>
    public const int MostSteps = 1_000_000;

    /// <summary>Turns an expression of <c>x</c> and <c>y</c> into a function.</summary>
    /// <param name="expression">The right-hand side, as understood by <see cref="ExpressionEvaluator" />.</param>
    /// <returns>The function; it throws <see cref="FormatException" /> where the expression is undefined.</returns>
    /// <exception cref="FormatException">The expression is malformed.</exception>
    public static Func<double, double, double> FunctionOf(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        double At(double x, double y) => ExpressionEvaluator.Evaluate(expression, new Dictionary<string, double> { ["x"] = x, ["y"] = y });
        _ = At(1, 1);
        return At;
    }

    /// <summary>Integrates from <paramref name="x0" /> to <paramref name="x1" /> in equal steps.</summary>
    /// <param name="f">The right-hand side.</param>
    /// <param name="x0">The starting x.</param>
    /// <param name="y0">The value of y at <paramref name="x0" />.</param>
    /// <param name="x1">The end x (different from <paramref name="x0" />; it may be smaller to integrate backwards).</param>
    /// <param name="steps">The number of steps, 1 to <see cref="MostSteps" />.</param>
    /// <param name="method">The method.</param>
    /// <returns>The <c>steps + 1</c> points <c>(x, y)</c>, the first being the starting point.</returns>
    /// <exception cref="ArgumentException">The interval is empty or not finite.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps" /> is out of range.</exception>
    /// <exception cref="InvalidOperationException">The solution is no longer finite (it blew up), or <paramref name="f" /> is undefined at a point the method needs.</exception>
    public static IReadOnlyList<(double X, double Y)> Solve(Func<double, double, double> f, double x0, double y0, double x1, int steps, OdeMethod method)
    {
        ArgumentNullException.ThrowIfNull(f);
        ArgumentOutOfRangeException.ThrowIfLessThan(steps, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        if (!double.IsFinite(x0) || !double.IsFinite(x1) || !double.IsFinite(y0) || x0 == x1)
        {
            throw new ArgumentException("The range must be two different finite numbers and y0 must be finite.");
        }

        var h = (x1 - x0) / steps;
        var points = new List<(double, double)>(steps + 1) { (x0, y0) };
        var y = y0;
        for (var step = 0; step < steps; step++)
        {
            var x = x0 + step * h;
            try
            {
                y += h * Slope(f, x, y, h, method);
            }
            catch (FormatException failure)
            {
                throw new InvalidOperationException($"The solution cannot continue past x = {x:G6}: {failure.Message}");
            }

            if (!double.IsFinite(y))
            {
                throw new InvalidOperationException($"The solution blew up near x = {x + h:G6}.");
            }

            points.Add((x0 + (step + 1) * h, y));
        }

        return points;
    }

    private static double Slope(Func<double, double, double> f, double x, double y, double h, OdeMethod method)
    {
        switch (method)
        {
            case OdeMethod.Euler:
                return f(x, y);
            case OdeMethod.Heun:
                var first = f(x, y);
                return (first + f(x + h, y + h * first)) / 2;
            default:
                var k1 = f(x, y);
                var k2 = f(x + h / 2, y + h / 2 * k1);
                var k3 = f(x + h / 2, y + h / 2 * k2);
                var k4 = f(x + h, y + h * k3);
                return (k1 + 2 * k2 + 2 * k3 + k4) / 6;
        }
    }
}
