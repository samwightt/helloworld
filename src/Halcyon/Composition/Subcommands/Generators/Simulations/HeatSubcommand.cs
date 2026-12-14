using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon heat</c>: lets heat spread from hot spots across a plate and prints snapshots of it.</summary>
internal sealed class HeatSubcommand : OptionsSubcommand<(int Size, int Spots, PlateEdge Edge, int Steps, int Frames, int Seed)>
{
    private const string Size = "--size";
    private const string Spots = "--spots";
    private const string Edge = "--edge";
    private const string Steps = "--steps";
    private const string Frames = "--frames";
    private const string Seed = "--seed";

    private static readonly NamedChoices<PlateEdge> Edges = new("edge", ("insulated", PlateEdge.Insulated), ("cold", PlateEdge.Cold));

    /// <inheritdoc />
    public override string Name => "heat";

    /// <inheritdoc />
    public override string Summary => "Let heat diffuse from hot spots across a plate (the heat equation) and print snapshots.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon heat [{Size} <n>] [{Spots} <n>] [{Edge} {Edges.Usage}] [{Steps} <n>] [{Frames} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Spots, Edge, Steps, Frames, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Spots, PlateEdge Edge, int Steps, int Frames, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, HeatDiffusion.LeastSize, HeatDiffusion.MostSize, 24, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Spots, 1, HeatDiffusion.MostSpots, 3, out var spots, out problem)
            || !Edges.TryResolve(parsed, Edge, PlateEdge.Insulated, out var edge, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 0, HeatDiffusion.MostSteps, 150, out var steps, out problem)
            || !parsed.TryGetBoundedNumber(Frames, 1, 20, 1, out var frames, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (size, spots, edge, steps, frames, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Spots, PlateEdge Edge, int Steps, int Frames, int Seed) options, SubcommandIo io)
    {
        var plate = HeatDiffusion.Heat(options.Size, options.Spots, options.Edge, new Random(options.Seed));
        var done = 0;
        for (var frame = 1; frame <= options.Frames; frame++)
        {
            var target = (int)((long)options.Steps * frame / options.Frames);
            plate.Run(target - done);
            done = target;
            if (frame > 1)
            {
                io.Out.WriteLine();
            }

            foreach (var line in plate.Render())
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"step {done}: peak {plate.Peak:0.##}, total heat {plate.Total:0.##}"));
        }

        return ExitCode.Success;
    }
}
