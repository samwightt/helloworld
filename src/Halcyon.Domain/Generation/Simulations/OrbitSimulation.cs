using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>One planet circling the star: where it began, the ellipse it follows (from Kepler's laws) and the path it was integrated along.</summary>
/// <param name="Start">The distance from the star at the start (the farthest point of the orbit).</param>
/// <param name="SemiMajorAxis">Half the long axis of the ellipse.</param>
/// <param name="Eccentricity">How stretched the ellipse is: 0 is a circle.</param>
/// <param name="Period">The time for one revolution.</param>
/// <param name="Path">The positions after every step, relative to the star at the origin.</param>
internal sealed record Planet(double Start, double SemiMajorAxis, double Eccentricity, double Period, IReadOnlyList<(double X, double Y)> Path)
{
    /// <summary>Gets the nearest approach to the star, from the ellipse.</summary>
    public double Periapsis => SemiMajorAxis * (1 - Eccentricity);

    /// <summary>Gets the smallest distance from the star that the integration actually reached.</summary>
    public double ClosestReached => Path.Min(p => Math.Sqrt(p.X * p.X + p.Y * p.Y));
}

/// <summary>A small solar system: a heavy star with planets that start at the far end of their orbits and are integrated with the leapfrog method under Newtonian gravity (the planets are light enough not to disturb each other).</summary>
internal sealed class OrbitSimulation
{
    /// <summary>The fewest planets.</summary>
    public const int LeastPlanets = 1;

    /// <summary>The most planets.</summary>
    public const int MostPlanets = 8;

    /// <summary>The largest eccentricity, as a percentage (a nearly collapsing orbit would need tiny steps).</summary>
    public const int MostEccentricityPercent = 90;

    /// <summary>The most orbits of the outermost planet that may be simulated.</summary>
    public const int MostOrbits = 20;

    /// <summary>The smallest side of the drawing.</summary>
    public const int LeastSide = 12;

    /// <summary>The largest side of the drawing.</summary>
    public const int MostSide = 200;

    /// <summary>The star's gravitational parameter G·M, in the simulation's units.</summary>
    public const double StarMass = 1000;

    private const int StepsPerShortestPeriod = 600;

    private OrbitSimulation(IReadOnlyList<Planet> planets, double timeStep) => (Planets, TimeStep) = (planets, timeStep);

    /// <summary>Gets the time between recorded positions.</summary>
    public double TimeStep { get; }

    /// <summary>Gets the planets, innermost first.</summary>
    public IReadOnlyList<Planet> Planets { get; }

    /// <summary>Builds and runs a system.</summary>
    /// <param name="planets">How many planets, <see cref="LeastPlanets" /> to <see cref="MostPlanets" />.</param>
    /// <param name="eccentricityPercent">How stretched each orbit is (0 to 90 per cent).</param>
    /// <param name="orbits">How many orbits of the outermost planet to run, 1 to <see cref="MostOrbits" />.</param>
    /// <param name="random">The source of the planets' distances and starting angles.</param>
    /// <returns>The simulated system.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static OrbitSimulation Run(int planets, int eccentricityPercent, int orbits, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(planets, LeastPlanets);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(planets, MostPlanets);
        ArgumentOutOfRangeException.ThrowIfNegative(eccentricityPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(eccentricityPercent, MostEccentricityPercent);
        ArgumentOutOfRangeException.ThrowIfLessThan(orbits, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(orbits, MostOrbits);
        var e = eccentricityPercent / 100.0;
        var starts = Enumerable.Range(0, planets).Select(i => 5.0 * (i + 1) * (0.9 + 0.2 * random.NextDouble())).Order().ToArray();
        var angles = starts.Select(_ => random.NextDouble() * 2 * Math.PI).ToArray();
        var periods = starts.Select(start => Period(start / (1 + e))).ToArray();
        var dt = periods.Min() / StepsPerShortestPeriod;
        var steps = (int)Math.Ceiling(periods.Max() * orbits / dt);
        var result = new List<Planet>();
        for (var i = 0; i < planets; i++)
        {
            var a = starts[i] / (1 + e);
            result.Add(new Planet(starts[i], a, e, periods[i], Integrate(starts[i], angles[i], e, dt, steps)));
        }

        return new OrbitSimulation(result, dt);
    }

    /// <summary>Gets the period of an orbit by Kepler's third law: T = 2π√(a³/GM).</summary>
    /// <param name="semiMajorAxis">Half the long axis.</param>
    /// <returns>The time for one revolution.</returns>
    public static double Period(double semiMajorAxis) => 2 * Math.PI * Math.Sqrt(Math.Pow(semiMajorAxis, 3) / StarMass);

    /// <summary>Draws every orbit's trail with the planet's number, the star as <c>*</c> and a legend line.</summary>
    /// <param name="width">The columns.</param>
    /// <param name="height">The rows.</param>
    /// <returns>The picture and legend.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        var reach = Planets.Max(p => p.Start) * 1.05;
        // Terminal cells are about twice as tall as wide, so a column spans half the distance a row does.
        var halfHeight = Math.Max(reach, reach * 2 * height / width);
        var halfWidth = halfHeight * width / (2.0 * height);
        var canvas = new PlotCanvas(width, height, -halfWidth, halfWidth, -halfHeight, halfHeight);
        foreach (var (planet, index) in Planets.Select((p, i) => (p, i)))
        {
            var mark = (char)('1' + index);
            foreach (var (x, y) in planet.Path)
            {
                canvas.Put(x, y, mark);
            }
        }

        canvas.Put(0, 0, '*');
        return [.. canvas.Lines(), "* star, " + string.Join(", ", Planets.Select((p, i) => $"{i + 1} = a {p.SemiMajorAxis:0.#}, e {p.Eccentricity:0.##}, period {p.Period:0.#}"))];
    }

    private static IReadOnlyList<(double X, double Y)> Integrate(double start, double angle, double eccentricity, double dt, int steps)
    {
        var speed = Math.Sqrt(StarMass * (1 - eccentricity) / start);
        double x = start * Math.Cos(angle), y = start * Math.Sin(angle);
        double vx = -speed * Math.Sin(angle), vy = speed * Math.Cos(angle);
        var path = new List<(double X, double Y)>(steps) { (x, y) };
        (double Ax, double Ay) Pull(double px, double py)
        {
            var r = Math.Sqrt(px * px + py * py);
            return (-StarMass * px / (r * r * r), -StarMass * py / (r * r * r));
        }

        var (ax, ay) = Pull(x, y);
        for (var step = 0; step < steps; step++)
        {
            vx += ax * dt / 2;
            vy += ay * dt / 2;
            x += vx * dt;
            y += vy * dt;
            (ax, ay) = Pull(x, y);
            vx += ax * dt / 2;
            vy += ay * dt / 2;
            path.Add((x, y));
        }

        return path;
    }
}
