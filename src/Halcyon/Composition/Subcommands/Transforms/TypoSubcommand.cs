using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Typos;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon typo</c>: sprinkles believable typing mistakes over a file or standard input, repeatably when given a seed.
/// </summary>
internal sealed class TypoSubcommand : ISubcommand
{
    private const string Rate = "--rate";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public string Name => "typo";

    /// <inheritdoc />
    public string Summary => "Add believable typing mistakes: swapped, dropped, doubled and mis-hit letters.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon typo [<file> | -] [{Rate} <percent>] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Rate, Seed], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Rate, 0, 100, 5, out var rate, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        io.Out.Write(Typist.Spoil(text, rate, new Random(seed)));
        return ExitCode.Success;
    }
}
