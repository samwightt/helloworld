using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class KernelDensityTests
{
    private static readonly double[] Sample = [1, 2, 2, 3, 3, 3, 4, 4, 5];

    [Fact]
    public void ItIntegratesToOne()
    {
        var grid = KernelDensity.Of(Sample).Grid(400);
        var step = grid[1].X - grid[0].X;

        Assert.Equal(1, grid.Sum(p => p.Density) * step, 2);
    }

    [Fact]
    public void ItPeaksAtTheCentreOfASymmetricSample()
    {
        var peak = KernelDensity.Of(Sample).Grid(101).MaxBy(p => p.Density)!;

        Assert.Equal(3, peak.X, 1);
    }

    [Fact]
    public void ItSeesTwoHumps()
    {
        var model = KernelDensity.Of([1, 1.1, 0.9, 1.05, 10, 10.1, 9.9, 10.05], 0.5);

        Assert.True(model.At(1) > model.At(5) * 5);
        Assert.True(model.At(10) > model.At(5) * 5);
    }

    [Fact]
    public void AGivenBandwidthIsUsedAndWiderSmoothsMore()
    {
        var narrow = KernelDensity.Of(Sample, 0.2);
        var wide = KernelDensity.Of(Sample, 3);

        Assert.Equal(0.2, narrow.Bandwidth);
        Assert.True(narrow.Grid(50).Max(p => p.Density) > wide.Grid(50).Max(p => p.Density));
    }

    [Fact]
    public void ConstantDataNeedsABandwidth()
    {
        Assert.Throws<ArgumentException>(() => KernelDensity.Of([2, 2, 2]));
        Assert.Equal(0.5, KernelDensity.Of([2, 2, 2], 0.5).Bandwidth);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => KernelDensity.Of([1]));
        Assert.Throws<ArgumentException>(() => KernelDensity.Of(Sample, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => KernelDensity.Of(Sample).Grid(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => KernelDensity.Of(Sample).Grid(KernelDensity.MostPoints + 1));
    }
}
