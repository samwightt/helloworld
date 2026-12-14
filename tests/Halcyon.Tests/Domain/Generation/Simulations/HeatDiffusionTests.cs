using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class HeatDiffusionTests
{
    private static HeatDiffusion Plate(PlateEdge edge = PlateEdge.Insulated, int spots = 1, int seed = 1, int size = 21) => HeatDiffusion.Heat(size, spots, edge, new Random(seed));

    [Fact]
    public void ASpotStartsAtOneHundredDegrees()
    {
        var plate = Plate();

        Assert.Equal(100, plate.Peak, 12);
        Assert.Equal(100, plate.Total, 12);
    }

    [Fact]
    public void AnInsulatedPlateConservesItsHeat()
    {
        var plate = Plate(PlateEdge.Insulated, 3);

        plate.Run(500);

        Assert.Equal(300, plate.Total, 6);
    }

    [Fact]
    public void AnInsulatedPlateEventuallyEvensOut()
    {
        var plate = Plate(PlateEdge.Insulated, 1, 1, 11);

        plate.Run(5000);

        Assert.Equal(100.0 / 121, plate.Peak, 6);
    }

    [Fact]
    public void AColdEdgedPlateLosesHeat()
    {
        var plate = Plate(PlateEdge.Cold, 2);

        plate.Run(400);

        Assert.True(plate.Total < 100);
        Assert.True(plate.Total > 0);
    }

    [Fact]
    public void ThePeakFallsAsHeatSpreads()
    {
        var plate = Plate();
        var before = plate.Peak;

        plate.Run(10);

        Assert.True(plate.Peak < before / 2);
    }

    [Fact]
    public void HeatSpreadsSymmetricallyFromACentralSpot()
    {
        var found = Enumerable.Range(1, 40).Select(seed => Plate(PlateEdge.Cold, 1, seed, 5)).First(p => p.At(2, 2) == 100);

        found.Run(3);

        Assert.Equal(found.At(1, 2), found.At(3, 2), 12);
        Assert.Equal(found.At(2, 1), found.At(2, 3), 12);
        Assert.Equal(found.At(1, 2), found.At(2, 1), 12);
    }

    [Fact]
    public void NoTemperatureEverGoesNegative()
    {
        var plate = Plate(PlateEdge.Cold, 5);

        plate.Run(300);

        Assert.All(Enumerable.Range(0, 21).SelectMany(r => Enumerable.Range(0, 21).Select(c => plate.At(r, c))), t => Assert.True(t >= 0));
    }

    [Fact]
    public void RenderDrawsDoubleWideRowsScaledToThePeak()
    {
        var plate = Plate();
        plate.Run(20);

        var lines = plate.Render();

        Assert.Equal(21, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 42));
        Assert.Contains(lines, line => line.Contains("@@"));
    }

    [Fact]
    public void TheSameSeedGivesTheSamePlate()
    {
        var first = Plate(PlateEdge.Cold, 3, 4);
        var second = Plate(PlateEdge.Cold, 3, 4);
        first.Run(30);
        second.Run(30);

        Assert.Equal(first.Render(), second.Render());
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate(size: 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate(size: 151));
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate(spots: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate(spots: 51));
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate().Run(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Plate().Run(100_001));
    }
}
