using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary><c>halcyon nonogram</c>: makes a picture-cross puzzle (run-length clues for a hidden picture), optionally with its solution.</summary>
internal sealed class NonogramSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Density = "--density";
    private const string Seed = "--seed";
    private const string Solution = "--solution";

    /// <inheritdoc />
    public string Name => "nonogram";

    /// <inheritdoc />
    public string Summary => "Make a nonogram (picture-cross) puzzle, optionally with its solution.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon nonogram [{Width} <n>] [{Height} <n>] [{Density} <percent>] [{Solution}] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Height, Density, Seed], [Solution], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Width, Nonogram.MinimumSide, Nonogram.MaximumSide, 10, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Nonogram.MinimumSide, Nonogram.MaximumSide, width, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Density, 0, 100, 55, out var density, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        io.Out.WriteLine(Nonogram.Random(width, height, density / 100.0, new Random(seed)).Render(parsed.Has(Solution)));
        return ExitCode.Success;
    }
}
