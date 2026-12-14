using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon flock</c>: simulates a flock of boids and prints snapshots of it as it organises itself.</summary>
internal sealed class FlockSubcommand : OptionsSubcommand<(int Boids, int Steps, int Frames, int Width, int Height, int Seed)>
{
    private const string Boids = "--boids";
    private const string Steps = "--steps";
    private const string Frames = "--frames";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "flock";

    /// <inheritdoc />
    public override string Summary => "Simulate a flock of boids (separation, alignment, cohesion) and print snapshots as it organises.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon flock [{Boids} <{FlockSimulation.LeastBoids}-{FlockSimulation.MostBoids}>] [{Steps} <n>] [{Frames} <n>] [{Width} <n>] [{Height} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Boids, Steps, Frames, Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Boids, int Steps, int Frames, int Width, int Height, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Boids, FlockSimulation.LeastBoids, FlockSimulation.MostBoids, 60, out var boids, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 0, FlockSimulation.MostSteps, 150, out var steps, out problem)
            || !parsed.TryGetBoundedNumber(Frames, 1, 20, 1, out var frames, out problem)
            || !parsed.TryGetBoundedNumber(Width, FlockSimulation.LeastSide, FlockSimulation.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, FlockSimulation.LeastSide, FlockSimulation.MostSide, 24, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (boids, steps, frames, width, height, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Boids, int Steps, int Frames, int Width, int Height, int Seed) options, SubcommandIo io)
    {
        var flock = FlockSimulation.Scatter(options.Boids, options.Width, options.Height, new Random(options.Seed));
        var done = 0;
        for (var frame = 1; frame <= options.Frames; frame++)
        {
            var target = (int)((long)options.Steps * frame / options.Frames);
            flock.Advance(target - done);
            done = target;
            if (frame > 1)
            {
                io.Out.WriteLine();
            }

            foreach (var line in flock.Render())
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine($"step {done}, alignment {flock.Order.ToString("0.00", CultureInfo.InvariantCulture)}");
        }

        return ExitCode.Success;
    }
}
