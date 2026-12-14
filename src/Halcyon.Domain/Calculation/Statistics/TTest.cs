using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>Which t-test to run.</summary>
internal enum TTestKind
{
    /// <summary>Compare one sample's mean with a fixed value.</summary>
    OneSample,

    /// <summary>Compare two independent samples without assuming equal variances (Welch).</summary>
    Welch,

    /// <summary>Compare two independent samples assuming equal variances (Student).</summary>
    Pooled,

    /// <summary>Compare two samples measured on the same subjects, pair by pair.</summary>
    Paired,
}

/// <summary>The outcome of a t-test.</summary>
/// <param name="Kind">The test that was run.</param>
/// <param name="Difference">The estimated difference in means (sample mean minus the hypothesised value for a one-sample test).</param>
/// <param name="StandardError">The standard error of the difference.</param>
/// <param name="T">The t statistic.</param>
/// <param name="Degrees">The degrees of freedom.</param>
/// <param name="PValue">The two-sided p-value.</param>
/// <param name="Low">The lower end of the confidence interval of the difference.</param>
/// <param name="High">The upper end of the confidence interval of the difference.</param>
/// <param name="EffectSize">Cohen's d: the difference in units of the (pooled) standard deviation.</param>
internal sealed record TTestResult(TTestKind Kind, double Difference, double StandardError, double T, double Degrees, double PValue, double Low, double High, double EffectSize);

/// <summary>Student's t-tests: whether a mean differs from a value, or two means differ, with a confidence interval and effect size.</summary>
internal static class TTest
{
    /// <summary>Reads samples, one per line.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The samples.</returns>
    /// <exception cref="FormatException">A value is not a number.</exception>
    /// <exception cref="ArgumentException">A line has no or too many values.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> Parse(string text) => GroupComparison.ParseGroups(text);

    /// <summary>Runs a test.</summary>
    /// <param name="samples">One sample for <see cref="TTestKind.OneSample" />, otherwise two.</param>
    /// <param name="kind">The test.</param>
    /// <param name="hypothesis">The mean a one-sample test compares with (ignored otherwise).</param>
    /// <param name="confidence">The confidence level of the interval, strictly between 0 and 1.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The wrong number of samples, samples that are too small, unequal paired samples, zero variance, or a bad confidence level.</exception>
    public static TTestResult Run(IReadOnlyList<IReadOnlyList<double>> samples, TTestKind kind, double hypothesis = 0, double confidence = 0.95)
    {
        if (!(confidence > 0 && confidence < 1))
        {
            throw new ArgumentException("The confidence must be between 0 and 1.");
        }

        var expected = kind == TTestKind.OneSample ? 1 : 2;
        if (samples.Count != expected)
        {
            throw new ArgumentException($"Give {expected} line{(expected == 1 ? string.Empty : "s")} of numbers for this test, not {samples.Count}.");
        }

        if (samples.Any(s => s.Count < 2))
        {
            throw new ArgumentException("Each sample needs at least 2 values.");
        }

        return kind switch
        {
            TTestKind.OneSample => OneSample(samples[0], hypothesis, confidence, kind),
            TTestKind.Paired => Paired(samples[0], samples[1], confidence),
            _ => Independent(samples[0], samples[1], kind == TTestKind.Pooled, confidence),
        };
    }

    private static TTestResult OneSample(IReadOnlyList<double> sample, double hypothesis, double confidence, TTestKind kind)
    {
        var (mean, variance) = Moments(sample);
        return Finish(kind, mean - hypothesis, Math.Sqrt(variance / sample.Count), sample.Count - 1, Math.Sqrt(variance), confidence);
    }

    private static TTestResult Paired(IReadOnlyList<double> first, IReadOnlyList<double> second, double confidence)
    {
        if (first.Count != second.Count)
        {
            throw new ArgumentException("Paired samples must have the same number of values.");
        }

        var (mean, variance) = Moments([.. first.Zip(second, (a, b) => a - b)]);
        return Finish(TTestKind.Paired, mean, Math.Sqrt(variance / first.Count), first.Count - 1, Math.Sqrt(variance), confidence);
    }

    private static TTestResult Independent(IReadOnlyList<double> first, IReadOnlyList<double> second, bool pooled, double confidence)
    {
        var (m1, v1) = Moments(first);
        var (m2, v2) = Moments(second);
        double n1 = first.Count, n2 = second.Count;
        var pooledVariance = (((n1 - 1) * v1) + ((n2 - 1) * v2)) / (n1 + n2 - 2);
        if (pooled)
        {
            return Finish(TTestKind.Pooled, m1 - m2, Math.Sqrt(pooledVariance * ((1 / n1) + (1 / n2))), n1 + n2 - 2, Math.Sqrt(pooledVariance), confidence);
        }

        var a = v1 / n1;
        var b = v2 / n2;
        var degrees = a + b == 0 ? n1 + n2 - 2 : (a + b) * (a + b) / ((a * a / (n1 - 1)) + (b * b / (n2 - 1)));
        return Finish(TTestKind.Welch, m1 - m2, Math.Sqrt(a + b), degrees, Math.Sqrt(pooledVariance), confidence);
    }

    private static TTestResult Finish(TTestKind kind, double difference, double standardError, double degrees, double deviation, double confidence)
    {
        if (standardError == 0)
        {
            throw new ArgumentException("The values have no variance, so the test is undefined.");
        }

        var t = difference / standardError;
        var critical = CriticalValue(degrees, confidence);
        return new TTestResult(kind, difference, standardError, t, degrees, TestDistributions.StudentTwoSided(t, degrees), difference - (critical * standardError), difference + (critical * standardError), deviation == 0 ? 0 : difference / deviation);
    }

    /// <summary>Finds the t value that a two-sided test at the given confidence just reaches.</summary>
    /// <param name="degrees">The degrees of freedom.</param>
    /// <param name="confidence">The confidence level, strictly between 0 and 1.</param>
    /// <returns>The positive critical value.</returns>
    public static double CriticalValue(double degrees, double confidence)
    {
        double low = 0, high = 1;
        while (TestDistributions.StudentTwoSided(high, degrees) > 1 - confidence && high < 1e9)
        {
            high *= 2;
        }

        for (var i = 0; i < 80; i++)
        {
            var middle = (low + high) / 2;
            if (TestDistributions.StudentTwoSided(middle, degrees) > 1 - confidence)
            {
                low = middle;
            }
            else
            {
                high = middle;
            }
        }

        return (low + high) / 2;
    }

    private static (double Mean, double Variance) Moments(IReadOnlyList<double> values)
    {
        var mean = values.Average();
        return (mean, values.Sum(v => (v - mean) * (v - mean)) / (values.Count - 1));
    }
}
