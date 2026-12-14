using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class FlockSimulationTests
{
    private static FlockSimulation Flock(int seed = 1, int boids = 50) => FlockSimulation.Scatter(boids, 60, 20, new Random(seed));

    [Fact]
    public void ScatteringPlacesEveryBoidOnTheField()
    {
        var flock = Flock();

        Assert.Equal(50, flock.Count);
        Assert.All(flock.Positions, p =>
        {
            Assert.InRange(p.X, 0, 60);
            Assert.InRange(p.Y, 0, 20);
        });
    }

    [Fact]
    public void ARandomFlockIsNotAligned() => Assert.True(Flock(2, 200).Order < 0.3);

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void FlockingAlignsTheBoids(int seed)
    {
        var flock = Flock(seed);
        var before = flock.Order;

        flock.Advance(300);

        Assert.True(flock.Order > 0.7, $"order {flock.Order}");
        Assert.True(flock.Order > before);
    }

    [Fact]
    public void BoidsStayOnTheWrappingField()
    {
        var flock = Flock();

        flock.Advance(200);

        Assert.All(flock.Positions, p =>
        {
            Assert.InRange(p.X, 0, 60);
            Assert.InRange(p.Y, 0, 20);
        });
    }

    [Fact]
    public void EveryBoidMovesAtTheSameSpeedUntilItWraps()
    {
        var flock = Flock(5, 2);
        var before = flock.Positions[0];

        flock.Advance(1);
        var after = flock.Positions[0];

        var dx = Math.Abs(after.X - before.X);
        var dy = Math.Abs(after.Y - before.Y);
        if (dx < 30 && dy < 10)
        {
            Assert.Equal(FlockSimulation.Speed, Math.Sqrt(dx * dx + dy * dy), 9);
        }
    }

    [Fact]
    public void TheSameSeedGivesTheSameFlock()
    {
        var first = Flock(7);
        var second = Flock(7);
        first.Advance(50);
        second.Advance(50);

        Assert.Equal(first.Positions, second.Positions);
    }

    [Fact]
    public void ZeroStepsChangeNothing()
    {
        var flock = Flock();
        var before = flock.Positions;

        flock.Advance(0);

        Assert.Equal(before, flock.Positions);
    }

    [Fact]
    public void RenderShowsOneMarkPerOccupiedCell()
    {
        var flock = Flock(3, 30);
        flock.Advance(40);

        var lines = flock.Render();

        Assert.Equal(20, lines.Count);
        var marks = string.Concat(lines).Count(c => c != ' ');
        Assert.InRange(marks, 1, 30);
        Assert.All(string.Concat(lines).Where(c => c != ' '), c => Assert.Contains(c, "<>v^#"));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Flock(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Flock(1, 401));
        Assert.Throws<ArgumentOutOfRangeException>(() => FlockSimulation.Scatter(5, 3, 20, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Flock().Advance(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Flock().Advance(5001));
    }
}
