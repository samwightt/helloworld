using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon nonogram</c>: makes a picture-cross puzzle (run-length clues for a hidden picture), optionally with its solution.</summary>
internal sealed class NonogramSubcommand : OptionsSubcommand<(int Width, int Height, int Density, int Seed, bool Solution)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Density = "--density";
    private const string Seed = "--seed";
    private const string Solution = "--solution";

    /// <inheritdoc />
    public override string Name => "nonogram";

    /// <inheritdoc />
    public override string Summary => "Make a nonogram (picture-cross) puzzle, optionally with its solution.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon nonogram [{Width} <n>] [{Height} <n>] [{Density} <percent>] [{Solution}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Density, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solution];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Density, int Seed, bool Solution) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, Nonogram.MinimumSide, Nonogram.MaximumSide, 10, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Nonogram.MinimumSide, Nonogram.MaximumSide, width, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Density, 0, 100, 55, out var density, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, density, seed, parsed.Has(Solution));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Density, int Seed, bool Solution) options, SubcommandIo io)
    {
        io.Out.WriteLine(Nonogram.Random(options.Width, options.Height, options.Density / 100.0, new Random(options.Seed)).Render(options.Solution));
        return ExitCode.Success;
    }
}
