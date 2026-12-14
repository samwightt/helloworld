using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Typos;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon typo</c>: sprinkles believable typing mistakes over a file or standard input, repeatably when given a seed.
/// </summary>
internal sealed class TypoSubcommand : TextInputSubcommand<(int Rate, int Seed)>
{
    private const string Rate = "--rate";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "typo";

    /// <inheritdoc />
    public override string Summary => "Add believable typing mistakes: swapped, dropped, doubled and mis-hit letters.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon typo [<file> | -] [{Rate} <percent>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rate, Seed];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Rate, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Rate, 0, 100, 5, out var rate, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (rate, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Rate, int Seed) options, string text, SubcommandIo io)
    {
        io.Out.Write(Typist.Spoil(text, options.Rate, new Random(options.Seed)));
        return ExitCode.Success;
    }
}
