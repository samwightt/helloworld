using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class DoublePendulumTests
{
    [Fact]
    public void ItStartsAtTheReleasePosition()
    {
        var pendulum = DoublePendulum.Release(90, 0, 1);

        // Upper rod horizontal, lower rod hanging: tip at (1, -1).
        Assert.Equal(1, pendulum.Tip[0].X, 12);
        Assert.Equal(-1, pendulum.Tip[0].Y, 12);
    }

    [Fact]
    public void ARestingPendulumStaysAtRest()
    {
        var pendulum = DoublePendulum.Release(0, 0, 5);

        Assert.All(pendulum.Tip, p =>
        {
            Assert.Equal(0, p.X, 9);
            Assert.Equal(-2, p.Y, 9);
        });
    }

    [Fact]
    public void ItIsSampledEveryTwentyMilliseconds()
    {
        var pendulum = DoublePendulum.Release(30, 30, 2);

        Assert.Equal(101, pendulum.Tip.Count);
        Assert.Equal(0.02, pendulum.SampleInterval, 9);
    }

    [Fact]
    public void EnergyIsConserved()
    {
        var pendulum = DoublePendulum.Release(120, -10, 20);

        Assert.All(pendulum.Energy, e => Assert.Equal(pendulum.Energy[0], e, 3));
    }

    [Fact]
    public void TheLowerMassStaysWithinTwoUnitsOfThePivot() =>
        Assert.All(DoublePendulum.Release(150, 60, 10).Tip, p => Assert.True(p.X * p.X + p.Y * p.Y <= 4 + 1e-9));

    [Fact]
    public void SmallSwingsHaveTheLinearisedPeriod()
    {
        // For a small swing of both rods in phase-ish terms the slow normal mode has period 2π/√(g(2-√2)).
        var pendulum = DoublePendulum.Release(1, 1.414, 10);
        var xs = pendulum.Tip.Select(p => p.X).ToArray();
        var crossings = Enumerable.Range(1, xs.Length - 1).Where(i => xs[i - 1] > 0 && xs[i] <= 0).ToArray();

        var measured = (crossings[1] - crossings[0]) * pendulum.SampleInterval;

        Assert.Equal(2 * Math.PI / Math.Sqrt(DoublePendulum.Gravity * (2 - Math.Sqrt(2))), measured, 0);
    }

    [Fact]
    public void ChaosAmplifiesATinyDifference()
    {
        var one = DoublePendulum.Release(120, -10, 40);
        var other = DoublePendulum.Release(120.01, -10, 40);

        var time = one.DivergenceTime(other, 1);

        Assert.NotNull(time);
        Assert.InRange(time.Value, 2, 38);
    }

    [Fact]
    public void AGentleSwingStaysPredictable()
    {
        var one = DoublePendulum.Release(5, 5, 20);
        var other = DoublePendulum.Release(5.01, 5, 20);

        Assert.Null(one.DivergenceTime(other, 1));
    }

    [Fact]
    public void TheDrawingMarksPathStartPivotAndTwin()
    {
        var one = DoublePendulum.Release(120, -10, 10);
        var lines = one.Render(60, 24, DoublePendulum.Release(121, -10, 10));
        var picture = string.Concat(lines);

        Assert.Equal(24, lines.Count);
        Assert.Contains('S', picture);
        Assert.Contains('+', picture);
        Assert.Contains('x', picture);
        Assert.Contains('o', picture);
    }

    [Fact]
    public void ADrawingWithoutATwinHasNoTwinMarks() => Assert.DoesNotContain('x', string.Concat(DoublePendulum.Release(120, -10, 5).Render(40, 16)));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DoublePendulum.Release(10, 10, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => DoublePendulum.Release(10, 10, 601));
        Assert.Throws<ArgumentException>(() => DoublePendulum.Release(double.NaN, 10, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => DoublePendulum.Release(10, 10, 1).Render(3, 20));
    }
}
