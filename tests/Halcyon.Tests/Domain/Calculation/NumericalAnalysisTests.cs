using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class NumericalAnalysisTests
{
    private static Func<double, double> F(string expression) => NumericalAnalysis.FunctionOf(expression);

    [Fact]
    public void FunctionOfEvaluatesAtX() => Assert.Equal(11, F("x^2 + 2")(3));

    [Theory]
    [InlineData("x +")]
    [InlineData("y + 1")]
    public void FunctionOfRefusesBrokenExpressions(string expression) => Assert.Throws<FormatException>(() => F(expression));

    [Fact]
    public void FunctionOfAcceptsExpressionsUndefinedAtOne() => Assert.Equal(0, F("ln(x - 1)")(2));

    [Fact]
    public void RootsFindsBothRootsOfAParabola()
    {
        var roots = NumericalAnalysis.Roots(F("x^2 - 2"), -10, 10);

        Assert.Equal(2, roots.Count);
        Assert.Equal(-Math.Sqrt(2), roots[0], 9);
        Assert.Equal(Math.Sqrt(2), roots[1], 9);
    }

    [Fact]
    public void RootsOfCosineFollowThePeriod()
    {
        var roots = NumericalAnalysis.Roots(F("cos(x)"), 0, 10);

        Assert.Equal(3, roots.Count);
        Assert.All(roots.Zip([Math.PI / 2, 3 * Math.PI / 2, 5 * Math.PI / 2]), pair => Assert.Equal(pair.Second, pair.First, 8));
    }

    [Fact]
    public void RootsIncludeExactZerosAndSkipUndefinedRegions()
    {
        Assert.Contains(0.0, NumericalAnalysis.Roots(F("x"), -1, 1));
        Assert.Equal([1.0], NumericalAnalysis.Roots(F("sqrt(x) - 1"), -4, 4).Select(root => Math.Round(root, 9)));
    }

    [Fact]
    public void RootsOfAFunctionWithNoSignChangeAreEmpty() => Assert.Empty(NumericalAnalysis.Roots(F("x^2 + 1"), -5, 5));

    [Theory]
    [InlineData("sin(x)", 0, Math.PI, 2)]
    [InlineData("x^2", 0, 3, 9)]
    [InlineData("1/x", 1, 2.718281828459045, 1)]
    [InlineData("exp(-x^2)", -6, 6, 1.7724538509055159)]
    public void IntegralsMatchKnownValues(string expression, double from, double to, double expected) =>
        Assert.Equal(expected, NumericalAnalysis.Integral(F(expression), from, to), 8);

    [Fact]
    public void AnIntegralAcrossASingularityIsRefused() => Assert.Throws<FormatException>(() => NumericalAnalysis.Integral(F("1/x"), -1, 1));

    [Theory]
    [InlineData("x^3", 2, 12)]
    [InlineData("sin(x)", 0, 1)]
    [InlineData("exp(x)", 1, 2.718281828459045)]
    [InlineData("ln(x)", 4, 0.25)]
    public void DerivativesMatchKnownValues(string expression, double x, double expected) =>
        Assert.Equal(expected, NumericalAnalysis.Derivative(F(expression), x), 7);

    [Fact]
    public void ExtremumFindsTheMinimumAndMaximum()
    {
        var (minX, minValue) = NumericalAnalysis.Extremum(F("x^2 - 4*x"), 0, 5, false);
        var (maxX, maxValue) = NumericalAnalysis.Extremum(F("sin(x)"), 0, 3, true);

        Assert.Equal(2, minX, 6);
        Assert.Equal(-4, minValue, 10);
        Assert.Equal(Math.PI / 2, maxX, 6);
        Assert.Equal(1, maxValue, 10);
    }

    [Fact]
    public void EmptyIntervalsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => NumericalAnalysis.Roots(F("x"), 1, 1));
        Assert.Throws<ArgumentException>(() => NumericalAnalysis.Integral(F("x"), 2, 1));
        Assert.Throws<ArgumentException>(() => NumericalAnalysis.Extremum(F("x"), 0, double.NaN, false));
    }
}
