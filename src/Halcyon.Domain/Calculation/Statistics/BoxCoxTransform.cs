namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>A Box-Cox power transform: a single exponent that makes positive, skewed data as close to normal as a power can.</summary>
internal sealed class BoxCoxTransform
{
    /// <summary>The smallest exponent the search considers.</summary>
    public const double LeastLambda = -5;

    /// <summary>The largest exponent the search considers.</summary>
    public const double MostLambda = 5;

    private BoxCoxTransform(double lambda) => Lambda = lambda;

    /// <summary>Gets the exponent: 1 leaves the data alone (shifted), 0.5 is a square root, 0 a logarithm and -1 a reciprocal.</summary>
    public double Lambda { get; }

    /// <summary>Uses a given exponent.</summary>
    /// <param name="lambda">The exponent, within <see cref="LeastLambda" /> and <see cref="MostLambda" />.</param>
    /// <returns>The transform.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The exponent is out of range.</exception>
    public static BoxCoxTransform With(double lambda)
    {
        if (!(lambda >= LeastLambda && lambda <= MostLambda))
        {
            throw new ArgumentOutOfRangeException(nameof(lambda), $"The exponent must be between {LeastLambda} and {MostLambda}.");
        }

        return new BoxCoxTransform(lambda);
    }

    /// <summary>Finds the exponent that maximises the normal log-likelihood of the transformed data.</summary>
    /// <param name="values">At least 3 positive values that are not all equal.</param>
    /// <returns>The best transform, to within 0.001.</returns>
    /// <exception cref="ArgumentException">There are too few values, one is not positive, or they are all equal.</exception>
    public static BoxCoxTransform Fit(IReadOnlyList<double> values)
    {
        Validate(values);
        var sumLogs = values.Sum(Math.Log);
        double LogLikelihood(double lambda)
        {
            var y = Apply(values, lambda);
            var mean = y.Average();
            var variance = y.Sum(v => (v - mean) * (v - mean)) / y.Length;
            return (-values.Count / 2.0 * Math.Log(variance)) + ((lambda - 1) * sumLogs);
        }

        double low = LeastLambda, high = MostLambda;
        var best = 0.0;
        var step = 0.25;
        for (var pass = 0; pass < 6; pass++)
        {
            var bestValue = double.NegativeInfinity;
            for (var lambda = low; lambda <= high + 1e-12; lambda += step)
            {
                var value = LogLikelihood(lambda);
                if (value > bestValue)
                {
                    bestValue = value;
                    best = lambda;
                }
            }

            low = Math.Max(LeastLambda, best - step);
            high = Math.Min(MostLambda, best + step);
            step /= 5;
        }

        return new BoxCoxTransform(Math.Round(best, 3));
    }

    /// <summary>Transforms values.</summary>
    /// <param name="values">Positive values.</param>
    /// <returns>The transformed values: (x^lambda - 1) / lambda, or ln x when lambda is 0.</returns>
    /// <exception cref="ArgumentException">A value is not positive.</exception>
    public IReadOnlyList<double> Transform(IReadOnlyList<double> values)
    {
        if (values.Any(v => !(v > 0)))
        {
            throw new ArgumentException("Every value must be positive for a Box-Cox transform.");
        }

        return Apply(values, Lambda);
    }

    /// <summary>Names the familiar transform the exponent is closest to.</summary>
    /// <returns>A short description such as "logarithm".</returns>
    public string Describe() => Lambda switch
    {
        > 0.85 and < 1.15 => "close to none: the data is already about as normal as a power can make it",
        > 0.35 and < 0.65 => "about a square root",
        > -0.15 and < 0.15 => "about a logarithm",
        > -0.65 and < -0.35 => "about a reciprocal square root",
        > -1.15 and < -0.85 => "about a reciprocal",
        > 1.5 => "a power above 1 (the data is skewed left)",
        _ => $"a power of {Lambda:0.###}",
    };

    private static double[] Apply(IReadOnlyList<double> values, double lambda) =>
        [.. values.Select(v => Math.Abs(lambda) < 1e-9 ? Math.Log(v) : (Math.Pow(v, lambda) - 1) / lambda)];

    private static void Validate(IReadOnlyList<double> values)
    {
        if (values.Count < 3)
        {
            throw new ArgumentException("Give at least 3 values.");
        }

        if (values.Any(v => !(v > 0)))
        {
            throw new ArgumentException("Every value must be positive for a Box-Cox transform.");
        }

        if (values.Min() == values.Max())
        {
            throw new ArgumentException("The values are all equal.");
        }
    }
}
