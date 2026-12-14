using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class IsingModelTests
{
    private static IsingModel Model(bool allUp, int seed = 1, int size = 20) => IsingModel.Create(size, allUp, new Random(seed));

    [Fact]
    public void AnOrderedStartIsFullyMagnetisedWithTheLowestEnergy()
    {
        var model = Model(true);

        Assert.Equal(1, model.Magnetisation, 12);
        Assert.Equal(-2, model.EnergyPerSpin, 12);
    }

    [Fact]
    public void ARandomStartIsNearlyUnmagnetisedWithEnergyNearZero()
    {
        var model = Model(false, 3, 100);

        Assert.InRange(model.Magnetisation, -0.1, 0.1);
        Assert.InRange(model.EnergyPerSpin, -0.1, 0.1);
    }

    [Fact]
    public void ColdOrderedSpinsStayOrdered()
    {
        var model = Model(true);

        model.Run(100, 0.5);

        Assert.True(model.Magnetisation > 0.97);
        Assert.True(model.EnergyPerSpin < -1.9);
    }

    [Fact]
    public void HotSpinsLoseTheirOrder()
    {
        var model = Model(true, 2, 40);

        model.Run(200, 6);

        Assert.InRange(model.Magnetisation, -0.25, 0.25);
        Assert.True(model.EnergyPerSpin > -1);
    }

    [Fact]
    public void CoolingARandomMagnetLowersItsEnergy()
    {
        var model = Model(false, 4, 30);
        var before = model.EnergyPerSpin;

        model.Run(200, 1.0);

        Assert.True(model.EnergyPerSpin < before - 1);
    }

    [Fact]
    public void TheCriticalTemperatureMatchesOnsagersValue() => Assert.Equal(2.269185, IsingModel.CriticalTemperature, 4);

    [Fact]
    public void TheSameSeedGivesTheSameRun()
    {
        var first = Model(false, 9);
        var second = Model(false, 9);
        first.Run(20, 2);
        second.Run(20, 2);

        Assert.Equal(first.Render(), second.Render());
    }

    [Fact]
    public void RenderDrawsASquareOfTwoSymbols()
    {
        var lines = Model(false, 5, 12).Render();

        Assert.Equal(12, lines.Count);
        Assert.All(lines, line => Assert.Equal(12, line.Length));
        Assert.All(string.Concat(lines), c => Assert.Contains(c, "#."));
        Assert.All(Model(true, 1, 8).Render(), line => Assert.Equal("########", line));
    }

    [Fact]
    public void ZeroSweepsChangeNothing()
    {
        var model = Model(false);
        var before = model.Render();

        model.Run(0, 2);

        Assert.Equal(before, model.Render());
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true, 1, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true, 1, 201));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true).Run(-1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true).Run(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true).Run(1, 101));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(true).Run(20_001, 2));
    }
}
