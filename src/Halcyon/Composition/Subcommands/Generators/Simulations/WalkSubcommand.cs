using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon walk</c>: draws a random walk on a lattice, or measures how far many such walks spread.</summary>
internal sealed class WalkSubcommand : OptionsSubcommand<(int Steps, bool Avoiding, int Walks, int Width, int Height, int Seed)>
{
    private const string Steps = "--steps";
    private const string Avoiding = "--self-avoiding";
    private const string Walks = "--walks";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "walk";

    /// <inheritdoc />
    public override string Summary => "Draw a random (or self-avoiding) walk on a lattice, or measure how far many walks spread.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon walk [{Steps} <n>] [{Avoiding}] [{Walks} <n>] [{Width} <n>] [{Height} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Steps, Walks, Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Avoiding];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Steps, bool Avoiding, int Walks, int Width, int Height, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Steps, 1, RandomWalk.MostSteps, 500, out var steps, out problem)
            || !parsed.TryGetBoundedNumber(Walks, 0, RandomWalk.MostWalks, 0, out var walks, out problem)
            || !parsed.TryGetBoundedNumber(Width, RandomWalk.LeastSide, RandomWalk.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, RandomWalk.LeastSide, RandomWalk.MostSide, 26, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (steps, parsed.Has(Avoiding), walks, width, height, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Steps, bool Avoiding, int Walks, int Width, int Height, int Seed) options, SubcommandIo io)
    {
        var random = new Random(options.Seed);
        var kind = options.Avoiding ? "self-avoiding" : "random";
        if (options.Walks > 0)
        {
            var (spread, trapped) = RandomWalk.Spread(options.Steps, options.Walks, options.Avoiding, random);
            io.Out.WriteLine($"{options.Walks} {kind} walks of {options.Steps} steps: root-mean-square distance {spread.ToString("0.##", CultureInfo.InvariantCulture)} (square root of the steps is {Math.Sqrt(options.Steps).ToString("0.##", CultureInfo.InvariantCulture)}), {trapped} trapped");
            return ExitCode.Success;
        }

        var walk = RandomWalk.Take(options.Steps, options.Avoiding, random);
        foreach (var line in walk.Render(options.Width, options.Height))
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine($"{kind} walk of {walk.Steps} steps{(walk.Trapped ? " (trapped)" : string.Empty)}: ended {walk.Displacement.ToString("0.##", CultureInfo.InvariantCulture)} cells from the start, {walk.Distinct} distinct cells  (S start, E end, * revisited)");
        return ExitCode.Success;
    }
}
