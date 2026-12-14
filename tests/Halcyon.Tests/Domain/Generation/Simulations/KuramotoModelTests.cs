using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class KuramotoModelTests
{
    [Fact]
    public void RandomPhasesAreIncoherent() => Assert.InRange(KuramotoModel.Create(2000, 1, new Random(1)).Order, 0, 0.1);

    [Fact]
    public void IdenticalOscillatorsLockTogetherEvenWithWeakCoupling()
    {
        var model = KuramotoModel.Create(100, 0, new Random(2));
        model.Run(1, 60);

        Assert.True(model.Order > 0.99);
    }

    [Fact]
    public void ZeroCouplingNeverSynchronises()
    {
        var model = KuramotoModel.Create(500, 1, new Random(3));
        var history = model.Run(0, 20);

        Assert.True(history.Max() < 0.3);
    }

    [Fact]
    public void RunRecordsOneValuePerStep() => Assert.Equal(200, KuramotoModel.Create(10, 1, new Random(1)).Run(1, 10).Count);

    [Fact]
    public void TheCriticalCouplingMatchesTheGaussianFormula() => Assert.Equal(1.5958, KuramotoModel.CriticalCoupling(1), 4);

    [Fact]
    public void SweepOrderGrowsWithCoupling()
    {
        var orders = KuramotoModel.Sweep(200, 1, [0, 1, 3], 30, 5);

        Assert.True(orders[0] < orders[1] + 0.2);
        Assert.True(orders[2] > 0.8);
    }

    [Fact]
    public void HistogramCountsEveryOscillator()
    {
        var counts = KuramotoModel.Create(77, 1, new Random(1)).Histogram(8);

        Assert.Equal(8, counts.Length);
        Assert.Equal(77, counts.Sum());
    }

    [Fact]
    public void RenderPhasesLabelsEachSliceWithItsAngle()
    {
        var lines = KuramotoModel.Create(20, 1, new Random(1)).RenderPhases(4, 10).Split('\n');

        Assert.Equal(4, lines.Length);
        Assert.StartsWith("  0° |", lines[0]);
        Assert.StartsWith("270° |", lines[3]);
    }

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => KuramotoModel.Create(1, 1, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => KuramotoModel.Create(5, -1, new Random()));
        var model = KuramotoModel.Create(5, 1, new Random());
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Run(-1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Run(1, 201));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Histogram(0));
    }
}
