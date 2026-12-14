using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class BezierCurveTests
{
    private static BezierCurve Cubic() => BezierCurve.Of([(0, 0), (1, 3), (4, 3), (5, 0)]);

    [Fact]
    public void TheCurveStartsAndEndsAtTheOuterControlPoints()
    {
        var curve = Cubic();

        Assert.Equal((0.0, 0.0), curve.At(0));
        Assert.Equal((5.0, 0.0), curve.At(1));
        Assert.Equal(3, curve.Degree);
    }

    [Fact]
    public void ALineIsLinearlyInterpolated()
    {
        var (x, y) = BezierCurve.Of([(0, 0), (4, 8)]).At(0.25);

        Assert.Equal(1, x, 12);
        Assert.Equal(2, y, 12);
    }

    [Fact]
    public void AQuadraticMatchesItsFormula()
    {
        // (1-t)^2 P0 + 2t(1-t) P1 + t^2 P2 at t = 0.5 for (0,0) (1,2) (2,0) is (1, 1).
        var (x, y) = BezierCurve.Of([(0, 0), (1, 2), (2, 0)]).At(0.5);

        Assert.Equal(1, x, 12);
        Assert.Equal(1, y, 12);
    }

    [Fact]
    public void ACubicMatchesTheBernsteinForm()
    {
        var (x, y) = Cubic().At(0.5);

        Assert.Equal(0.125 * 0 + 0.375 * 1 + 0.375 * 4 + 0.125 * 5, x, 12);
        Assert.Equal(0.375 * 3 + 0.375 * 3, y, 12);
    }

    [Fact]
    public void SamplingGivesEvenlySpacedParameters()
    {
        var points = BezierCurve.Of([(0, 0), (10, 0)]).Sample(5);

        Assert.Equal([0.0, 2.5, 5.0, 7.5, 10.0], points.Select(p => p.X));
    }

    [Fact]
    public void ALinesLengthIsItsDistance() => Assert.Equal(5, BezierCurve.Of([(0, 0), (3, 4)]).Length(), 9);

    [Fact]
    public void AQuarterCircleApproximationHasAboutTheRightLength()
    {
        const double k = 0.5522847498;
        var curve = BezierCurve.Of([(1, 0), (1, k), (k, 1), (0, 1)]);

        Assert.Equal(Math.PI / 2, curve.Length(), 3);
    }

    [Fact]
    public void ParsePointReadsCommaSeparatedNumbers()
    {
        Assert.Equal((-1.5, 2.0), BezierCurve.ParsePoint("-1.5,2"));
        Assert.Throws<FormatException>(() => BezierCurve.ParsePoint("1;2"));
        Assert.Throws<FormatException>(() => BezierCurve.ParsePoint("1,2,3"));
        Assert.Throws<FormatException>(() => BezierCurve.ParsePoint("a,b"));
    }

    [Fact]
    public void ThePictureShowsCurvePolygonAndControlPoints()
    {
        var lines = Cubic().Render(40, 12);

        Assert.Equal(12, lines.Count);
        var picture = string.Concat(lines);
        Assert.Equal(4, picture.Count(c => c == 'O'));
        Assert.Contains('*', picture);
        Assert.Contains('.', picture);
        Assert.Equal('O', lines[^1][0]);
        Assert.Equal('O', lines[0][7 + 1]);
    }

    [Fact]
    public void ADegeneratePointStillDraws() => Assert.Contains('O', string.Concat(BezierCurve.Of([(2, 2), (2, 2)]).Render(10, 10)));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => BezierCurve.Of([(0, 0)]));
        Assert.Throws<ArgumentException>(() => BezierCurve.Of([.. Enumerable.Range(0, 21).Select(i => ((double)i, 0.0))]));
        Assert.Throws<ArgumentException>(() => BezierCurve.Of([(0, 0), (double.NaN, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cubic().Sample(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cubic().Render(3, 12));
    }
}
