using Halcyon.Domain.Calculation.Statistics;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Logic;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions for arithmetic: number sequences, expressions, calculus, plots, regression and logic, the Lua counterparts of the <c>Generators/Mathematics</c> subcommands (<c>sequence</c>, <c>calc</c>, <c>plot</c>, <c>numeric</c>, <c>truth</c>) and <c>fit</c>.</summary>
internal static class LuaMathFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("sequence", args => string.Join('\n', NumberSequence.Terms(Choice(args, 0, SequenceKind.Fibonacci), CountOr(args, 1, 10), args.Count > 2 && args[2] is not null ? Count(args, 2) : 0))),
        new("calc", Calc),
        new("plot", args => Guard(() => string.Join('\n', FunctionPlot.Render(Text(args, 0).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), RealOr(args, 1, -10), RealOr(args, 2, 10), CountOr(args, 3, 61), CountOr(args, 4, 21), args.Count > 5 && args[5] is not null ? Real(args, 5) : null, args.Count > 6 && args[6] is not null ? Real(args, 6) : null)))),
        new("roots", args => Guard(() => string.Join('\n', NumericalAnalysis.Roots(NumericalAnalysis.FunctionOf(Text(args, 0)), RealOr(args, 1, -10), RealOr(args, 2, 10)).Select(root => root.ToString("G10", System.Globalization.CultureInfo.InvariantCulture))))),
        new("integral", args => Guard(() => NumericalAnalysis.Integral(NumericalAnalysis.FunctionOf(Text(args, 0)), Real(args, 1), Real(args, 2)))),
        new("derivative", args => Guard(() => NumericalAnalysis.Derivative(NumericalAnalysis.FunctionOf(Text(args, 0)), Real(args, 1)))),
        new("extremum", args => Guard(() => Extremum(args))),
        new("fit", args => Guard(() => string.Join('\n', PolynomialFit.Fit(PolynomialFit.ParsePoints(Text(args, 0)), CountOr(args, 1, 1)).Describe(CountOr(args, 2, 6))))),
        new("scatter", args => Guard(() => Scatter(args))),
        new("signal", args => Guard(() => Signal(args))),
        new("spectrum", args => Guard(() => string.Join('\n', SpectrumAnalysis.Of(SpectrumAnalysis.ParseSamples(Text(args, 0)), RealOr(args, 1, 1), Choice(args, 3, SpectrumWindow.Hann)).Report(CountOr(args, 2, 5))))),
        new("filter", args => Guard(() => string.Join('\n', SeriesFilter.Apply(SeriesFilter.Parse(Text(args, 0)), Choice(args, 1, FilterMethod.MovingAverage), CountOr(args, 2, 5), RealOr(args, 3, 0.3)).Select(value => (Math.Round(value, 12) + 0.0).ToString("G6", System.Globalization.CultureInfo.InvariantCulture))))),
        new("autocorrelate", args => Guard(() => Autocorrelate(args))),
        new("abtest_p", args => Guard(() => Abtest(args).PValue)),
        new("abtest_lift", args => Guard(() => Abtest(args).Lift)),
        new("abtest_chance", args => Guard(() => Abtest(args).ChanceBBeatsA)),
        new("sampsize", args => Guard(() => (double)SampleSizePlanner.PerGroup(Real(args, 0), Real(args, 1), RealOr(args, 2, 0.05), RealOr(args, 3, 0.8)))),
        new("normal_quantile", args => Guard(() => Distributions.NormalQuantile(Real(args, 0)))),
        new("normal_cdf", args => Guard(() => Distributions.NormalCdf(Real(args, 0)))),
        new("changepoints", args => Guard(() => string.Join(' ', ChangePointDetector.Detect(SeriesFilter.Parse(Text(args, 0)), CountOr(args, 1, 3), RealOr(args, 2, 1)).Skip(1).Select(segment => segment.Start)))),
        new("survival_median", args => Guard(() => KaplanMeier.Median(KaplanMeier.Estimate(KaplanMeier.Parse(Text(args, 0)))))),
        new("anova_p", args => Guard(() => GroupComparison.Compare(GroupComparison.ParseGroups(Text(args, 0))).FPValue)),
        new("correlate", args => Guard(() =>
        {
            var result = Correlation.Of(PolynomialFit.ParsePoints(Text(args, 0)));
            return TextOr(args, 1, "pearson").ToLowerInvariant() switch
            {
                "pearson" => result.Pearson.Coefficient,
                "spearman" => result.Spearman.Coefficient,
                _ => throw new ArgumentException("The method must be pearson or spearman."),
            };
        })),
        new("histogram", args => Guard(() => string.Join(' ', Histogram.Of(SeriesFilter.Parse(Text(args, 0)), args.Count > 1 && args[1] is not null ? Count(args, 1) : null).Select(bin => bin.Count)))),
        new("forecast", args => Guard(() => string.Join(' ', HoltWintersForecast.Of(SeriesFilter.Parse(Text(args, 0)), CountOr(args, 1, 5), args.Count > 2 && args[2] is not null ? Count(args, 2) : null).Values.Select(v => v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture))))),
        new("outliers", args => Guard(() =>
        {
            var method = Choice(args, 1, OutlierMethod.Tukey);
            return string.Join(' ', OutlierDetector.Find(SeriesFilter.Parse(Text(args, 0)), method, RealOr(args, 2, OutlierDetector.DefaultThreshold(method))).Select(o => o.Index));
        })),
        new("interpolate", args => Guard(() => Interpolation.Through(PolynomialFit.ParsePoints(Text(args, 0)), Choice(args, 2, InterpolationMethod.Spline)).At(Real(args, 1)))),
        new("lp", args => Guard(() => Optimum(args)?.Values is { } values ? string.Join(' ', values.Select(v => v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture))) : null)),
        new("lp_value", args => Guard(() => Optimum(args)?.Objective)),
        new("bayes", args => Guard(() => new DiagnosticTest(Real(args, 0), Real(args, 1), Real(args, 2)).Sequence(args.Count > 3 && args[3] is not null ? Words(args, 3).Select(ParseResult) : [true]).Last())),
        new("trend", args => Guard(() => Trend(args))),
        new("chisq_p", args => Guard(() => ChiSquareTest.Test(ChiSquareTest.Parse(Text(args, 0))).PValue)),
        new("chisq_v", args => Guard(() => ChiSquareTest.Test(ChiSquareTest.Parse(Text(args, 0))).EffectSize)),
        new("chisq_cdf", args => Guard(() => 1 - TestDistributions.ChiSquareUpperTail(Real(args, 0), Real(args, 1)))),
        new("regress", args => Guard(() => RegressionStatistic(args))),
        new("regress_predict", args => Guard(() => MultipleRegression.Fit(MultipleRegression.Parse(Text(args, 0))).Predict(Words(args, 1).Select(w => double.Parse(w, System.Globalization.CultureInfo.InvariantCulture)).ToList()))),
        new("kde", args => Guard(() => KernelDensity.Of(SeriesFilter.Parse(Text(args, 0)), RealOr(args, 2, 0)).At(Real(args, 1)))),
        new("kde_bandwidth", args => Guard(() => KernelDensity.Of(SeriesFilter.Parse(Text(args, 0)), RealOr(args, 1, 0)).Bandwidth)),
        new("ttest", args => Guard(() => TTestStatistic(args))),
        new("ranktest", args => Guard(() => RankTestStatistic(args))),
        new("permtest", args => Guard(() => PermutationStatistic(args))),
        new("multitest", args => Guard(() => string.Join(' ', MultipleComparisons.Adjust(SeriesFilter.Parse(Text(args, 0)), Choice(args, 1, CorrectionMethod.Holm)).Select(a => a.Adjusted.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture))))),
        new("normtest", args => Guard(() => NormalityStatistic(args))),
        new("power", args => Guard(() => args.Count > 3 && args[3] is not null
            ? TTestPower.Power(Count(args, 3), Real(args, 0), RealOr(args, 1, 0.05), !Flag(args, 4))
            : (double)TTestPower.Plan(Real(args, 0), RealOr(args, 1, 0.05), RealOr(args, 2, 0.8), !Flag(args, 4)).PerGroup)),
        new("kruskal", args => Guard(() => KruskalStatistic(args))),
        new("pairwise", args => Guard(() => string.Join('\n', PairwiseComparisons.Compare(GroupComparison.ParseGroups(Text(args, 0)), Choice(args, 1, CorrectionMethod.Holm)).Select(c => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{c.First + 1} {c.Second + 1} {c.Difference:0.######} {c.Adjusted:0.######}"))))),
        new("qq", args => Guard(() =>
        {
            var plot = QuantilePlot.Of(SeriesFilter.Parse(Text(args, 0)));
            return string.Join('\n', ScatterPlot.Render(plot.Points, x => plot.Intercept + (plot.Slope * x), CountOr(args, 1, 60), CountOr(args, 2, 20)));
        })),
        new("qq_straightness", args => Guard(() => QuantilePlot.Of(SeriesFilter.Parse(Text(args, 0))).Correlation)),
        new("boxcox", args => Guard(() =>
        {
            var values = SeriesFilter.Parse(Text(args, 0));
            var transform = args.Count > 1 && args[1] is not null ? BoxCoxTransform.With(Real(args, 1)) : BoxCoxTransform.Fit(values);
            return string.Join(' ', transform.Transform(values).Select(v => v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture)));
        })),
        new("boxcox_lambda", args => Guard(() => BoxCoxTransform.Fit(SeriesFilter.Parse(Text(args, 0))).Lambda)),
        new("percentile", args => Guard(() => EmpiricalDistribution.Of(SeriesFilter.Parse(Text(args, 0))).Quantile(Real(args, 1) / 100))),
        new("percentile_rank", args => Guard(() => EmpiricalDistribution.Of(SeriesFilter.Parse(Text(args, 0))).Rank(Real(args, 1)) * 100)),
        new("truth", args => Guard(() => string.Join('\n', BooleanExpression.Parse(Text(args, 0)).RenderTable()))),
        new("equivalent", args => Guard(() => BooleanExpression.Parse(Text(args, 0)).DescribeComparison(BooleanExpression.Parse(Text(args, 1))))),
    ];

    private static object? Signal(IReadOnlyList<object?> args)
    {
        var tones = Words(args, 0).Select(SignalSynthesizer.ParseTone).ToList();
        var samples = SignalSynthesizer.Synthesize(tones, Choice(args, 4, Waveform.Sine), CountOr(args, 1, 64), RealOr(args, 2, 1), RealOr(args, 5, 0), RealOr(args, 6, 0), new Random(Seed(args, 3)));
        return string.Join('\n', samples.Select(value => (Math.Round(value, 12) + 0.0).ToString("G6", System.Globalization.CultureInfo.InvariantCulture)));
    }

    private static object? Trend(IReadOnlyList<object?> args)
    {
        var result = TrendTest.Of(SeriesFilter.Parse(Text(args, 0)));
        return TextOr(args, 1, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "slope" => result.Slope,
            "tau" => result.Tau,
            "z" => result.Z,
            _ => throw new ArgumentException("The statistic must be p, slope, tau or z."),
        };
    }

    private static bool ParseResult(string word) => word.ToLowerInvariant() switch
    {
        "positive" => true,
        "negative" => false,
        _ => throw new ArgumentException($"A result must be positive or negative, not '{word}'."),
    };

    private static LinearSolution? Optimum(IReadOnlyList<object?> args)
    {
        var solution = LinearProgram.Parse(Text(args, 0)).Solve();
        return solution.Outcome == LinearOutcome.Optimal ? solution : null;
    }

    private static object? RegressionStatistic(IReadOnlyList<object?> args)
    {
        var model = MultipleRegression.Fit(MultipleRegression.Parse(Text(args, 0)));
        var what = TextOr(args, 1, "r2").ToLowerInvariant();
        if (what.StartsWith("coef", StringComparison.Ordinal) || what == "p-values")
        {
            return string.Join(' ', model.Terms.Select(t => (what == "p-values" ? t.PValue : t.Value).ToString("0.######", System.Globalization.CultureInfo.InvariantCulture)));
        }

        return what switch
        {
            "r2" => model.RSquared,
            "adjusted" => model.AdjustedRSquared,
            "f" => model.F,
            "p" => model.FPValue,
            "error" => model.ResidualStandardError,
            _ => throw new ArgumentException("The statistic must be r2, adjusted, f, p, error, coefficients or p-values."),
        };
    }

    private static object? TTestStatistic(IReadOnlyList<object?> args)
    {
        var kind = TextOr(args, 1, "welch").ToLowerInvariant() switch
        {
            "welch" => TTestKind.Welch,
            "pooled" => TTestKind.Pooled,
            "paired" => TTestKind.Paired,
            "one-sample" => TTestKind.OneSample,
            _ => throw new ArgumentException("The test must be welch, pooled, paired or one-sample."),
        };
        var result = TTest.Run(TTest.Parse(Text(args, 0)), kind, RealOr(args, 3, 0));
        return TextOr(args, 2, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "t" => result.T,
            "difference" => result.Difference,
            "low" => result.Low,
            "high" => result.High,
            "d" => result.EffectSize,
            _ => throw new ArgumentException("The statistic must be p, t, difference, low, high or d."),
        };
    }

    private static object? RankTestStatistic(IReadOnlyList<object?> args)
    {
        var samples = SamplePair.Parse(Text(args, 0));
        var result = MannWhitney.Test(samples.First, samples.Second);
        return TextOr(args, 1, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "u" => result.U,
            "z" => result.Z,
            "superiority" => result.ProbabilityOfSuperiority,
            "rank-biserial" => result.RankBiserial,
            _ => throw new ArgumentException("The statistic must be p, u, z, superiority or rank-biserial."),
        };
    }

    private static object? PermutationStatistic(IReadOnlyList<object?> args)
    {
        var samples = SamplePair.Parse(Text(args, 0));
        var result = PermutationTest.Run(samples.First, samples.Second, CountOr(args, 1, 10_000), new Random(Seed(args, 2)));
        return TextOr(args, 3, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "difference" => result.Observed,
            "low" => result.NullLow,
            "high" => result.NullHigh,
            _ => throw new ArgumentException("The statistic must be p, difference, low or high."),
        };
    }

    private static object? NormalityStatistic(IReadOnlyList<object?> args)
    {
        var result = NormalityTest.Jarque(SeriesFilter.Parse(Text(args, 0)));
        return TextOr(args, 1, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "statistic" => result.Statistic,
            "skewness" => result.Skewness,
            "kurtosis" => result.ExcessKurtosis,
            _ => throw new ArgumentException("The statistic must be p, statistic, skewness or kurtosis."),
        };
    }

    private static object? KruskalStatistic(IReadOnlyList<object?> args)
    {
        var result = KruskalWallis.Test(GroupComparison.ParseGroups(Text(args, 0)));
        return TextOr(args, 1, "p").ToLowerInvariant() switch
        {
            "p" => result.PValue,
            "h" => result.H,
            "epsilon" => result.EpsilonSquared,
            _ => throw new ArgumentException("The statistic must be p, h or epsilon."),
        };
    }

    private static object? Autocorrelate(IReadOnlyList<object?> args)
    {
        var values = SeriesFilter.Parse(Text(args, 0));
        return Autocorrelation.Of(values, CountOr(args, 1, Math.Max(1, values.Count / 2))).Period;
    }

    private static object? Scatter(IReadOnlyList<object?> args)
    {
        var points = PolynomialFit.ParsePoints(Text(args, 0));
        var curve = args.Count > 1 && args[1] is not null ? PolynomialFit.Fit(points, Count(args, 1)).Predict : (Func<double, double>?)null;
        return string.Join('\n', ScatterPlot.Render(points, curve, CountOr(args, 2, 61), CountOr(args, 3, 21)));
    }

    private static object? Extremum(IReadOnlyList<object?> args)
    {
        var (x, value) = NumericalAnalysis.Extremum(NumericalAnalysis.FunctionOf(Text(args, 0)), RealOr(args, 1, -10), RealOr(args, 2, 10), Flag(args, 3));
        return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{x:G10} {value:G10}");
    }

    private static object? Calc(IReadOnlyList<object?> args)
    {
        try
        {
            return ExpressionEvaluator.Evaluate(Text(args, 0));
        }
        catch (FormatException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static ConversionResult Abtest(IReadOnlyList<object?> args) =>
        ConversionTest.Compare(WholeCount(args, 0), WholeCount(args, 1), WholeCount(args, 2), WholeCount(args, 3), 20000, new Random(Seed(args, 4)));

    private static long WholeCount(IReadOnlyList<object?> args, int index) =>
        Real(args, index) is var value && value == Math.Floor(value) && value >= 0 && value <= long.MaxValue
            ? (long)value
            : throw new ArgumentException($"argument {index + 1} must be a whole number that is not negative.");
}
