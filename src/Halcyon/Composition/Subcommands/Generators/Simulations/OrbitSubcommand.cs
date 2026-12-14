using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon orbit</c>: simulates planets circling a star and draws their orbits.</summary>
internal sealed class OrbitSubcommand : OptionsSubcommand<(int Planets, int Eccentricity, int Orbits, int Width, int Height, int Seed)>
{
    private const string Planets = "--planets";
    private const string Eccentricity = "--eccentricity";
    private const string Orbits = "--orbits";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "orbit";

    /// <inheritdoc />
    public override string Summary => "Simulate planets orbiting a star under gravity (Kepler's laws) and draw their orbits.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon orbit [{Planets} <{OrbitSimulation.LeastPlanets}-{OrbitSimulation.MostPlanets}>] [{Eccentricity} <0-{OrbitSimulation.MostEccentricityPercent}>] [{Orbits} <1-{OrbitSimulation.MostOrbits}>] [{Width} <n>] [{Height} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Planets, Eccentricity, Orbits, Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Planets, int Eccentricity, int Orbits, int Width, int Height, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Planets, OrbitSimulation.LeastPlanets, OrbitSimulation.MostPlanets, 4, out var planets, out problem)
            || !parsed.TryGetBoundedNumber(Eccentricity, 0, OrbitSimulation.MostEccentricityPercent, 30, out var eccentricity, out problem)
            || !parsed.TryGetBoundedNumber(Orbits, 1, OrbitSimulation.MostOrbits, 1, out var orbits, out problem)
            || !parsed.TryGetBoundedNumber(Width, OrbitSimulation.LeastSide, OrbitSimulation.MostSide, 80, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, OrbitSimulation.LeastSide, OrbitSimulation.MostSide, 30, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (planets, eccentricity, orbits, width, height, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Planets, int Eccentricity, int Orbits, int Width, int Height, int Seed) options, SubcommandIo io)
    {
        var system = OrbitSimulation.Run(options.Planets, options.Eccentricity, options.Orbits, new Random(options.Seed));
        foreach (var line in system.Render(options.Width, options.Height))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
