using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon prng</c>: runs small pseudo-random number generators and plots their consecutive pairs.</summary>
internal sealed class PrngSubcommand : OptionsSubcommand<(GeneratorKind Kind, ulong Seed, int Count, bool Scatter)>
{
    private static readonly NamedChoices<GeneratorKind> Generators = new(
        "generator",
        ("splitmix64", GeneratorKind.SplitMix64),
        ("pcg32", GeneratorKind.Pcg32),
        ("xorshift32", GeneratorKind.Xorshift32),
        ("ansic", GeneratorKind.AnsiC),
        ("randu", GeneratorKind.Randu),
        ("middle-square", GeneratorKind.MiddleSquare));

    private const string Algorithm = "--algorithm";
    private const string Seed = "--seed";
    private const string Count = "--count";
    private const string Scatter = "--scatter";

    /// <inheritdoc />
    public override string Name => "prng";

    /// <inheritdoc />
    public override string Summary => "Run small pseudo-random generators (xorshift, PCG, RANDU...) and plot their consecutive pairs.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon prng [{Algorithm} {Generators.Usage}] [{Seed} <n>] [{Count} <n>] [{Scatter}]   (default splitmix64, seed 1, 10 numbers; {Scatter} defaults to 3000)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Algorithm, Seed, Count];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Scatter];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (GeneratorKind Kind, ulong Seed, int Count, bool Scatter) options, out string? problem)
    {
        options = default;
        var scatter = parsed.Has(Scatter);
        ulong seed = 1;
        if (!Generators.TryResolve(parsed, Algorithm, GeneratorKind.SplitMix64, out var kind, out problem)
            || !parsed.TryGetBoundedNumber(Count, 1, PseudoRandom.MostCount, scatter ? 3000 : 10, out var count, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Seed, out var text) && !ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out seed))
        {
            problem = $"'{text}' is not a whole number from 0 to {ulong.MaxValue}.";
            return false;
        }

        options = (kind, seed, count, scatter);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((GeneratorKind Kind, ulong Seed, int Count, bool Scatter) options, SubcommandIo io)
    {
        var values = PseudoRandom.Draw(options.Kind, options.Seed, options.Count);
        if (options.Scatter)
        {
            io.Out.WriteLine($"{options.Count} consecutive pairs (x, next x), x across, next x up");
            foreach (var row in PseudoRandom.Scatter(options.Kind, values, 60, 24))
            {
                io.Out.WriteLine($"|{row}|");
            }

            return ExitCode.Success;
        }

        foreach (var value in values)
        {
            io.Out.WriteLine(value);
        }

        return ExitCode.Success;
    }
}
