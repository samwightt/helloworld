namespace Halcyon.Domain.Calculation;

/// <summary>Samplers for the continuous distributions the simulations and statistics need.</summary>
internal static class Distributions
{
    /// <summary>Draws from a standard normal distribution with the Box-Muller transform.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A normally distributed value with mean 0 and standard deviation 1.</returns>
    public static double Normal(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
    }

    /// <summary>Draws from a gamma distribution with scale 1 using the Marsaglia-Tsang method.</summary>
    /// <param name="shape">The shape, at least 1.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A gamma-distributed value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="shape" /> is below 1.</exception>
    public static double Gamma(double shape, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(shape, 1);
        ArgumentNullException.ThrowIfNull(random);
        var d = shape - (1.0 / 3);
        var c = 1 / Math.Sqrt(9 * d);
        while (true)
        {
            double x, v;
            do
            {
                x = Normal(random);
                v = 1 + (c * x);
            }
            while (v <= 0);
            v = v * v * v;
            var u = random.NextDouble();
            if (Math.Log(1 - u) < (0.5 * x * x) + d - (d * v) + (d * Math.Log(v)))
            {
                return d * v;
            }
        }
    }

    /// <summary>Draws from a beta distribution as a ratio of gamma draws.</summary>
    /// <param name="alpha">The first shape, at least 1.</param>
    /// <param name="beta">The second shape, at least 1.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A value between 0 and 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A shape is below 1.</exception>
    public static double Beta(double alpha, double beta, Random random)
    {
        var x = Gamma(alpha, random);
        return x / (x + Gamma(beta, random));
    }

    /// <summary>Gives the probability that a standard normal value is at most the given one.</summary>
    /// <param name="z">The value.</param>
    /// <returns>The cumulative probability, accurate to about 1e-7.</returns>
    public static double NormalCdf(double z) => 1 - (0.5 * Erfc(z / Math.Sqrt(2)));

    /// <summary>Computes the complementary error function with a Chebyshev fit.</summary>
    /// <param name="x">The argument.</param>
    /// <returns>erfc(x), with relative error below 1.2e-7.</returns>
    public static double Erfc(double x)
    {
        var z = Math.Abs(x);
        var t = 1 / (1 + (0.5 * z));
        double[] coefficients = [1.00002368, 0.37409196, 0.09678418, -0.18628806, 0.27886807, -1.13520398, 1.48851587, -0.82215223, 0.17087277];
        var series = 0.0;
        for (var i = coefficients.Length - 1; i >= 0; i--)
        {
            series = coefficients[i] + (t * series);
        }

        var poly = -(z * z) - 1.26551223 + (t * series);
        var result = t * Math.Exp(poly);
        return x >= 0 ? result : 2 - result;
    }
}
