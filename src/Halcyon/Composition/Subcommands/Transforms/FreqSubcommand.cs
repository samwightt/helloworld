using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon freq</c>: counts how often each character, letter, word, line or letter pair occurs in a file or standard input,
/// most frequent first, as <c>item count</c> lines that <c>halcyon chart</c> can draw.
/// </summary>
internal sealed class FreqSubcommand : ISubcommand
{
    private const string By = "--by";
    private const string Top = "--top";
    private const string IgnoreCase = "--ignore-case";

    private static readonly NamedChoices<FrequencyUnit> Units = new(
        "unit",
        ("words", FrequencyUnit.Words), ("letters", FrequencyUnit.Letters), ("characters", FrequencyUnit.Characters), ("lines", FrequencyUnit.Lines), ("pairs", FrequencyUnit.Pairs));

    /// <inheritdoc />
    public string Name => "freq";

    /// <inheritdoc />
    public string Summary => "Count how often each word, letter, character, line or letter pair occurs.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon freq [<file> | -] [{By} {Units.Usage}] [{Top} <n>] [{IgnoreCase}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [By, Top], [IgnoreCase], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Units.TryResolve(parsed, By, FrequencyUnit.Words, out var unit, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 1000, 10, out var top, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        foreach (var (item, count) in FrequencyCounter.Count(text, unit, parsed.Has(IgnoreCase)).Take(top))
        {
            io.Out.WriteLine($"{item} {count}");
        }

        return ExitCode.Success;
    }
}
