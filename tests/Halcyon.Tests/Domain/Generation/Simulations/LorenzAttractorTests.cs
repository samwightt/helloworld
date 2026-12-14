using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class LorenzAttractorTests
{
    private static LorenzAttractor Classic(int steps = 5000) => LorenzAttractor.Integrate(10, 28, 8.0 / 3, steps, 0.01);

    [Fact]
    public void ItRecordsOnePointPerStep() => Assert.Equal(1234, Classic(1234).Path.Count);

    [Fact]
    public void TheClassicTrajectoryStaysOnTheBoundedAttractor()
    {
        var path = Classic().Path;

        Assert.All(path, p => Assert.InRange(p.X, -25, 25));
        Assert.All(path, p => Assert.InRange(p.Z, 0, 55));
        Assert.Contains(path, p => p.X > 5);
        Assert.Contains(path, p => p.X < -5);
    }

    [Fact]
    public void IntegrationIsDeterministic() => Assert.Equal(Classic(300).Path, Classic(300).Path);

    [Fact]
    public void BelowTheChaoticThresholdTheTrajectoryFallsToAFixedPoint()
    {
        var last = LorenzAttractor.Integrate(10, 0.5, 8.0 / 3, 3000, 0.01).Path[^1];

        Assert.Equal(0, last.X, 3);
        Assert.Equal(0, last.Z, 3);
    }

    [Fact]
    public void AboveOneTheTrajectorySettlesOnTheNonzeroFixedPoint()
    {
        var last = LorenzAttractor.Integrate(10, 10, 8.0 / 3, 6000, 0.01).Path[^1];

        Assert.Equal(Math.Sqrt(8.0 / 3 * 9), last.X, 3);
        Assert.Equal(9, last.Z, 3);
    }

    [Fact]
    public void ADivergingSystemIsReported() => Assert.Throws<InvalidOperationException>(() => LorenzAttractor.Integrate(10, 900, 8.0 / 3, 20000, 0.05));

    [Fact]
    public void TheButterflyFillsTheRequestedGrid()
    {
        var lines = Classic(20000).Render(LorenzPlane.XZ, 40, 16);

        Assert.Equal(16, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 40));
        Assert.Contains(lines, line => line.Contains('@') || line.Contains('#'));
    }

    [Theory]
    [InlineData((int)LorenzPlane.XZ)]
    [InlineData((int)LorenzPlane.XY)]
    [InlineData((int)LorenzPlane.YZ)]
    public void EveryPlaneDraws(int plane) => Assert.Contains(Classic().Render((LorenzPlane)plane, 30, 12), line => line.Trim().Length > 0);

    [Fact]
    public void NoStepsDrawNothing() => Assert.All(Classic(0).Render(LorenzPlane.XZ, 20, 10), line => Assert.Equal(string.Empty, line));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LorenzAttractor.Integrate(10, 28, 1, -1, 0.01));
        Assert.Throws<ArgumentOutOfRangeException>(() => LorenzAttractor.Integrate(10, 28, 1, 10, 0));
        Assert.Throws<ArgumentException>(() => LorenzAttractor.Integrate(double.NaN, 28, 1, 10, 0.01));
        Assert.Throws<ArgumentOutOfRangeException>(() => Classic(10).Render(LorenzPlane.XZ, 2, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => Classic(10).Render(LorenzPlane.XZ, 20, 500));
    }
}
