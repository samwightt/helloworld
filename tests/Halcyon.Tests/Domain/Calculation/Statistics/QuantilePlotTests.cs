using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class QuantilePlotTests
{
    private static double[] Gaussian(int n, int seed)
    {
        var random = new Random(seed);
        return [.. Enumerable.Range(0, n).Select(_ => 10 + (2 * Distributions.Normal(random)))];
    }

    [Fact]
    public void NormalDataIsStraightWithTheRightCentreAndSpread()
    {
        var plot = QuantilePlot.Of(Gaussian(800, 1));

        Assert.True(plot.Correlation > 0.998);
        Assert.InRange(plot.Intercept, 9.8, 10.2);
        Assert.InRange(plot.Slope, 1.7, 2.3);
    }

    [Fact]
    public void SkewedDataIsLessStraight()
    {
        var normal = QuantilePlot.Of(Gaussian(500, 2));
        var skewed = QuantilePlot.Of([.. Gaussian(500, 2).Select(Math.Exp)]);

        Assert.True(skewed.Correlation < normal.Correlation - 0.02);
    }

    [Fact]
    public void PointsAreSortedOnBothAxes()
    {
        var plot = QuantilePlot.Of([5, 1, 3, 2, 4]);

        Assert.Equal([1.0, 2.0, 3.0, 4.0, 5.0], plot.Points.Select(p => p.Y));
        Assert.Equal(plot.Points.Select(p => p.X).Order(), plot.Points.Select(p => p.X));
        Assert.Equal(0, plot.Points[2].X, 9);
    }

    [Fact]
    public void ALinearRampIsNearlyStraight() => Assert.True(QuantilePlot.Of([.. Enumerable.Range(1, 50).Select(i => (double)i)]).Correlation > 0.98);

    [Fact]
    public void MostlyEqualValuesStillGiveALine()
    {
        var plot = QuantilePlot.Of([1, 1, 1, 1, 1, 1, 1, 9]);

        Assert.True(plot.Slope > 0);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => QuantilePlot.Of([1, 2]));
        Assert.Throws<ArgumentException>(() => QuantilePlot.Of([2, 2, 2]));
    }
}
