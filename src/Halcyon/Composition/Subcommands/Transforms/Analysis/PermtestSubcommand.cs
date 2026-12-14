using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon permtest</c>: tests whether two samples' means differ by shuffling which sample each value belongs to.</summary>
internal sealed class PermtestSubcommand : TextInputSubcommand<(int Permutations, int Seed)>
{
    private const string Permutations = "--permutations";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "permtest";

    /// <inheritdoc />
    public override string Summary => "Test whether two samples' means differ by shuffling the group labels.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon permtest [<file> | -] [{Permutations} <{PermutationTest.LeastPermutations}-{PermutationTest.MostPermutations}>] [{Seed} <n>]   (two samples, one per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Permutations, Seed];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Permutations, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Permutations, PermutationTest.LeastPermutations, PermutationTest.MostPermutations, 10_000, out var permutations, out problem)
            || !parsed.TryGetSeed(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (permutations, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Permutations, int Seed) options, string text, SubcommandIo io)
    {
        try
        {
            var samples = TTest.Parse(text);
            if (samples.Count != 2)
            {
                return SubcommandCatalog.Refuse(this, io, $"Give 2 lines of numbers, not {samples.Count}.");
            }

            var r = PermutationTest.Run(samples[0], samples[1], options.Permutations, new Random(options.Seed));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"observed difference in means {r.Observed:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"by chance alone, shuffling {r.Permutations} times, the difference stays within {r.NullLow:0.####} to {r.NullHigh:0.####} 95% of the time"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"p = {r.PValue:0.####}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
