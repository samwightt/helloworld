namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>The tail probabilities of the Student t and F distributions, which significance tests turn their statistics into p-values with. Both reduce to the regularised incomplete beta function.</summary>
internal static class TestDistributions
{
    private static readonly double[] Lanczos =
    [
        76.18009172947146, -86.50532032941677, 24.01409824083091,
        -1.231739572450155, 0.1208650973866179e-2, -0.5395239384953e-5,
    ];

    /// <summary>Computes the natural logarithm of the gamma function.</summary>
    /// <param name="x">A positive number.</param>
    /// <returns>ln Γ(x).</returns>
    public static double LogGamma(double x)
    {
        var y = x;
        var tmp = x + 5.5;
        tmp -= (x + 0.5) * Math.Log(tmp);
        var series = 1.000000000190015;
        foreach (var coefficient in Lanczos)
        {
            series += coefficient / ++y;
        }

        return -tmp + Math.Log(2.5066282746310005 * series / x);
    }

    /// <summary>Computes the regularised incomplete beta function I<sub>x</sub>(a, b).</summary>
    /// <param name="a">The first shape, positive.</param>
    /// <param name="b">The second shape, positive.</param>
    /// <param name="x">The upper limit, from 0 to 1.</param>
    /// <returns>The value, from 0 to 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A shape is not positive or x is outside 0 to 1.</exception>
    public static double RegularizedBeta(double a, double b, double x)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(a);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(b);
        ArgumentOutOfRangeException.ThrowIfLessThan(x, 0.0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(x, 1.0);
        if (x is 0 or 1)
        {
            return x;
        }

        var front = Math.Exp(LogGamma(a + b) - LogGamma(a) - LogGamma(b) + (a * Math.Log(x)) + (b * Math.Log(1 - x)));
        return x < (a + 1) / (a + b + 2)
            ? front * Fraction(a, b, x) / a
            : 1 - (front * Fraction(b, a, 1 - x) / b);
    }

    /// <summary>Computes the two-sided p-value of a Student t statistic.</summary>
    /// <param name="t">The statistic.</param>
    /// <param name="degreesOfFreedom">The degrees of freedom, positive (need not be whole).</param>
    /// <returns>The chance of a statistic at least this far from zero if there is no real difference.</returns>
    public static double StudentTwoSided(double t, double degreesOfFreedom) =>
        RegularizedBeta(degreesOfFreedom / 2, 0.5, degreesOfFreedom / (degreesOfFreedom + (t * t)));

    /// <summary>Computes the upper-tail p-value of an F statistic.</summary>
    /// <param name="f">The statistic, not negative.</param>
    /// <param name="numerator">The numerator degrees of freedom, positive.</param>
    /// <param name="denominator">The denominator degrees of freedom, positive.</param>
    /// <returns>The chance of an F at least this large if there is no real difference.</returns>
    public static double FUpperTail(double f, double numerator, double denominator) =>
        RegularizedBeta(denominator / 2, numerator / 2, denominator / (denominator + (numerator * f)));

    private static double Fraction(double a, double b, double x)
    {
        const double tiny = 1e-300;
        var c = 1.0;
        var d = 1 - ((a + b) * x / (a + 1));
        d = 1 / (Math.Abs(d) < tiny ? tiny : d);
        var h = d;
        for (var m = 1; m <= 300; m++)
        {
            var even = 2 * m;
            var term = m * (b - m) * x / ((a + even - 1) * (a + even));
            d = 1 + (term * d);
            d = 1 / (Math.Abs(d) < tiny ? tiny : d);
            c = 1 + (term / (Math.Abs(c) < tiny ? tiny : c));
            h *= d * c;
            term = -(a + m) * (a + b + m) * x / ((a + even) * (a + even + 1));
            d = 1 + (term * d);
            d = 1 / (Math.Abs(d) < tiny ? tiny : d);
            c = 1 + (term / (Math.Abs(c) < tiny ? tiny : c));
            var delta = d * c;
            h *= delta;
            if (Math.Abs(delta - 1) < 1e-14)
            {
                break;
            }
        }

        return h;
    }
}
