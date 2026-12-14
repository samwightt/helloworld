using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class InterpolationTests
{
    private static Interpolation Through(InterpolationMethod method, params (double, double)[] points) => Interpolation.Through(points, method);

    [Fact]
    public void LinearJoinsPointsWithStraightLines()
    {
        var line = Through(InterpolationMethod.Linear, (0, 0), (10, 100), (20, 100));

        Assert.Equal(25, line.At(2.5));
        Assert.Equal(100, line.At(15));
    }

    [Theory]
    [InlineData((int)InterpolationMethod.Linear)]
    [InlineData((int)InterpolationMethod.Lagrange)]
    [InlineData((int)InterpolationMethod.Spline)]
    [InlineData((int)InterpolationMethod.Nearest)]
    public void EveryMethodPassesThroughTheKnownPoints(int method)
    {
        var curve = Through((InterpolationMethod)method, (3, 7), (0, 1), (1, 4), (2, 2));

        Assert.Equal([1.0, 4.0, 2.0, 7.0], new[] { 0.0, 1, 2, 3 }.Select(x => Math.Round(curve.At(x), 9)));
    }

    [Fact]
    public void LagrangeReproducesAPolynomialExactly()
    {
        var curve = Through(InterpolationMethod.Lagrange, (0, 1), (1, 2), (2, 5), (3, 10));

        Assert.Equal(3.25, curve.At(1.5), 9);
        Assert.Equal((2.5 * 2.5) + 1, curve.At(2.5), 9);
    }

    [Fact]
    public void ASplineReproducesALineExactly()
    {
        var curve = Through(InterpolationMethod.Spline, (0, 1), (1, 3), (2, 5), (4, 9));

        Assert.Equal(6.0, curve.At(2.5), 9);
    }

    [Fact]
    public void ASplineApproximatesASmoothFunctionClosely()
    {
        var points = Enumerable.Range(0, 11).Select(i => ((double)i, Math.Sin(i / 2.0))).ToArray();
        var curve = Interpolation.Through(points, InterpolationMethod.Spline);

        Assert.InRange(Math.Abs(curve.At(3.3) - Math.Sin(1.65)), 0, 0.005);
    }

    [Fact]
    public void NearestPicksTheCloserPoint()
    {
        var curve = Through(InterpolationMethod.Nearest, (0, 5), (10, 9));

        Assert.Equal(5, curve.At(4));
        Assert.Equal(9, curve.At(6));
    }

    [Fact]
    public void PointsMayComeInAnyOrder()
    {
        var curve = Through(InterpolationMethod.Linear, (10, 1), (0, 0));

        Assert.Equal((0, 10), (curve.Low, curve.High));
        Assert.Equal(0.5, curve.At(5));
    }

    [Fact]
    public void OutsideTheDataIsRefused()
    {
        var curve = Through(InterpolationMethod.Linear, (0, 0), (1, 1));

        Assert.Throws<ArgumentOutOfRangeException>(() => curve.At(1.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => curve.At(double.NaN));
    }

    [Fact]
    public void BadPointSetsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => Interpolation.Through([(1, 1)], InterpolationMethod.Linear));
        Assert.Throws<ArgumentException>(() => Interpolation.Through([(1, 1), (1, 2)], InterpolationMethod.Linear));
        Assert.Throws<ArgumentException>(() => Interpolation.Through(Enumerable.Range(0, 26).Select(i => ((double)i, 0.0)).ToArray(), InterpolationMethod.Lagrange));
    }
}
