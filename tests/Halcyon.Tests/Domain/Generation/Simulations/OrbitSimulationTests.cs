using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class OrbitSimulationTests
{
    private static OrbitSimulation System(int planets = 3, int eccentricity = 30, int orbits = 1, int seed = 1) =>
        OrbitSimulation.Run(planets, eccentricity, orbits, new Random(seed));

    private static double Radius((double X, double Y) p) => Math.Sqrt(p.X * p.X + p.Y * p.Y);

    [Fact]
    public void PlanetsAreOrderedFromTheStarOutwards()
    {
        var starts = System(6).Planets.Select(p => p.Start).ToArray();

        Assert.Equal(6, starts.Length);
        Assert.Equal(starts.Order(), starts);
    }

    [Fact]
    public void ThesameSeedGivesTheSameSystem() => Assert.Equal(System().Planets[1].Path, System().Planets[1].Path);

    [Fact]
    public void PlanetsBeginAtTheFarEndOfTheirOrbits()
    {
        var planet = System().Planets[0];

        Assert.Equal(planet.Start, Radius(planet.Path[0]), 9);
        Assert.Equal(planet.SemiMajorAxis * (1 + planet.Eccentricity), planet.Start, 9);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    [InlineData(70)]
    public void ThePlanetReachesTheEllipsesNearestPoint(int eccentricity)
    {
        var planet = System(1, eccentricity).Planets[0];

        Assert.Equal(planet.Periapsis, planet.ClosestReached, 1);
    }

    [Fact]
    public void ACircularOrbitStaysAtOneDistance()
    {
        var planet = System(2, 0).Planets[1];

        Assert.All(planet.Path, p => Assert.Equal(planet.Start, Radius(p), 1));
    }

    [Fact]
    public void KeplersThirdLawGivesThePeriod()
    {
        Assert.Equal(2 * Math.PI * Math.Sqrt(1000.0 / 1000), OrbitSimulation.Period(10), 9);
        Assert.Equal(8, OrbitSimulation.Period(40) / OrbitSimulation.Period(10), 9);
    }

    [Fact]
    public void ThePlanetReturnsToItsStartAfterOnePeriod()
    {
        var system = System(1, 40);
        var planet = system.Planets[0];
        var index = (int)Math.Round(planet.Period / system.TimeStep);

        var (x, y) = planet.Path[index];

        Assert.Equal(planet.Path[0].X, x, 0);
        Assert.Equal(planet.Path[0].Y, y, 0);
    }

    [Fact]
    public void EnergyIsConservedAlongTheOrbit()
    {
        var system = System(1, 50);
        var planet = system.Planets[0];
        double Energy(int i)
        {
            var (x0, y0) = planet.Path[i];
            var (x1, y1) = planet.Path[i + 1];
            var (vx, vy) = ((x1 - x0) / system.TimeStep, (y1 - y0) / system.TimeStep);
            var (mx, my) = ((x0 + x1) / 2, (y0 + y1) / 2);
            return (vx * vx + vy * vy) / 2 - OrbitSimulation.StarMass / Math.Sqrt(mx * mx + my * my);
        }

        var expected = -OrbitSimulation.StarMass / (2 * planet.SemiMajorAxis);

        Assert.Equal(expected, Energy(0), 0);
        Assert.Equal(expected, Energy(planet.Path.Count / 2), 0);
    }

    [Fact]
    public void MoreOrbitsRunLonger() => Assert.True(System(2, 30, 3).Planets[0].Path.Count > 2 * System(2, 30, 1).Planets[0].Path.Count);

    [Fact]
    public void ThePictureShowsTheStarEachPlanetAndALegend()
    {
        var lines = System(3).Render(70, 25);

        Assert.Equal(26, lines.Count);
        var picture = string.Concat(lines.Take(25));
        Assert.Contains('*', picture);
        Assert.All("123", digit => Assert.Contains(digit, picture));
        Assert.Contains("3 = a ", lines[^1]);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => System(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => System(9));
        Assert.Throws<ArgumentOutOfRangeException>(() => System(3, 91));
        Assert.Throws<ArgumentOutOfRangeException>(() => System(3, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => System(3, 30, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => System().Render(5, 30));
    }
}
