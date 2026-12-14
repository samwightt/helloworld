using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon percolate</c>: pours water through a random grid and shows whether it gets through, or estimates the chance over many grids.</summary>
internal sealed class PercolateSubcommand : OptionsSubcommand<(int Size, double Probability, int Trials, int Seed)>
{
    private const string Size = "--size";
    private const string Probability = "--p";
    private const string Trials = "--trials";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "percolate";

    /// <inheritdoc />
    public override string Summary => "Pour water through a random grid of open cells and see whether it percolates (critical p is 0.593).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon percolate [{Size} <n>] [{Probability} <0-1>] [{Trials} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Probability, Trials, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, double Probability, int Trials, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, Percolation.LeastSize, Percolation.MostSize, 40, out var size, out problem)
            || !parsed.TryGetBoundedDouble(Probability, 0, 1, 0.6, out var probability, out problem)
            || !parsed.TryGetBoundedNumber(Trials, 0, Percolation.MostTrials, 0, out var trials, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (size, probability, trials, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, double Probability, int Trials, int Seed) options, SubcommandIo io)
    {
        var random = new Random(options.Seed);
        var p = options.Probability.ToString("0.###", CultureInfo.InvariantCulture);
        if (options.Trials > 0)
        {
            var chance = Percolation.CrossingChance(options.Size, options.Probability, options.Trials, random);
            io.Out.WriteLine($"{options.Size}x{options.Size} grids at p = {p}: water got through in {(chance * 100).ToString("0.#", CultureInfo.InvariantCulture)}% of {options.Trials} trials (critical p {Percolation.CriticalProbability})");
            return ExitCode.Success;
        }

        var grid = Percolation.Generate(options.Size, options.Probability, random);
        foreach (var line in grid.Render())
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine($"p = {p} (critical {Percolation.CriticalProbability}): {(grid.Percolates ? "water gets through" : "water is blocked")}; {(grid.WetShare * 100).ToString("0", CultureInfo.InvariantCulture)}% of cells wet  (# wet, o dry open, . blocked)");
        return ExitCode.Success;
    }
}
