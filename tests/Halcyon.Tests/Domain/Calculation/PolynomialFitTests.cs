using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class PolynomialFitTests
{
    private static readonly (double X, double Y)[] Noisy = [(1, 3.1), (2, 4.9), (3, 7.2), (4, 8.8), (5, 11.1)];

    [Fact]
    public void ALineThroughExactPointsIsRecovered()
    {
        var fit = PolynomialFit.Fit([(0, 1), (1, 3), (2, 5), (3, 7)], 1);

        Assert.Equal(1, fit.Coefficients[0], 10);
        Assert.Equal(2, fit.Coefficients[1], 10);
        Assert.Equal(1, fit.RSquared, 10);
        Assert.Equal(0, fit.RootMeanSquareError, 8);
        Assert.Equal(4, fit.Points);
    }

    [Fact]
    public void ANoisyLineMatchesTheClosedFormRegression()
    {
        var fit = PolynomialFit.Fit(Noisy, 1);

        Assert.Equal(1.99, fit.Coefficients[1], 10);
        Assert.Equal(1.05, fit.Coefficients[0], 10);
        Assert.Equal(12.99, fit.Predict(6), 10);
        Assert.InRange(fit.RSquared, 0.99, 1);
    }

    [Fact]
    public void AParabolaIsRecoveredAtDegreeTwo()
    {
        var fit = PolynomialFit.Fit([(0, 1), (1, 0), (2, 3), (3, 10), (4, 21)], 2);

        Assert.Equal([1, -3, 2], fit.Coefficients.Select(c => Math.Round(c, 8)));
        Assert.Equal("y = 2x^2 - 3x + 1", fit.Equation(6));
    }

    [Fact]
    public void ALineFitsAParabolaPoorly()
    {
        var points = Enumerable.Range(-5, 11).Select(x => ((double)x, (double)(x * x))).ToList();

        Assert.Equal(0, PolynomialFit.Fit(points, 1).RSquared, 10);
        Assert.Equal(1, PolynomialFit.Fit(points, 2).RSquared, 10);
    }

    [Fact]
    public void AUnitCoefficientIsWrittenWithoutTheOne() =>
        Assert.Equal("y = x", PolynomialFit.Fit([(0, 0), (1, 1), (2, 2)], 1).Equation(4));

    [Fact]
    public void EquationOmitsZeroTermsAndHandlesNegativeLeadingCoefficients()
    {
        Assert.Equal("y = -x + 4", PolynomialFit.Fit([(0, 4), (1, 3), (2, 2)], 1).Equation(6));
        Assert.Equal("y = x^2", PolynomialFit.Fit([(-2, 4), (-1, 1), (0, 0), (1, 1), (2, 4)], 2).Equation(4));
    }

    [Fact]
    public void ParsePointsAcceptsSeparatorsAndComments()
    {
        var points = PolynomialFit.ParsePoints("# header\n1 2\n3,4\n5;6\n\n");

        Assert.Equal([(1.0, 2.0), (3.0, 4.0)], points.Take(2));
        Assert.Equal(3, points.Count);
    }

    [Theory]
    [InlineData("1\n")]
    [InlineData("1 2 3\n")]
    [InlineData("a b\n")]
    [InlineData("1 NaN\n")]
    public void ParsePointsRefusesBadLines(string text) => Assert.Throws<FormatException>(() => PolynomialFit.ParsePoints(text));

    [Fact]
    public void TooFewPointsBadDegreesAndDegenerateXAreRefused()
    {
        Assert.Throws<ArgumentException>(() => PolynomialFit.Fit([(1, 1)], 1));
        Assert.Throws<ArgumentException>(() => PolynomialFit.Fit(Noisy, 0));
        Assert.Throws<ArgumentException>(() => PolynomialFit.Fit(Noisy, PolynomialFit.MostDegree + 1));
        Assert.Throws<ArgumentException>(() => PolynomialFit.Fit([(2, 1), (2, 3), (2, 5)], 1));
    }
}
