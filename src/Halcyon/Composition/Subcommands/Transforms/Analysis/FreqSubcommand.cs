using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon freq</c>: counts how often each character, letter, word, line or letter pair occurs in a file or standard input,
/// most frequent first, as <c>item count</c> lines that <c>halcyon chart</c> can draw.
/// </summary>
internal sealed class FreqSubcommand : TextInputSubcommand<(FrequencyUnit Unit, int Top, bool IgnoreCase)>
{
    private const string By = "--by";
    private const string Top = "--top";
    private const string IgnoreCase = "--ignore-case";

    private static readonly NamedChoices<FrequencyUnit> Units = new(
        "unit",
        ("words", FrequencyUnit.Words), ("letters", FrequencyUnit.Letters), ("characters", FrequencyUnit.Characters), ("lines", FrequencyUnit.Lines), ("pairs", FrequencyUnit.Pairs));

    /// <inheritdoc />
    public override string Name => "freq";

    /// <inheritdoc />
    public override string Summary => "Count how often each word, letter, character, line or letter pair occurs.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon freq [<file> | -] [{By} {Units.Usage}] [{Top} <n>] [{IgnoreCase}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [By, Top];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [IgnoreCase];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (FrequencyUnit Unit, int Top, bool IgnoreCase) options, out string? problem)
    {
        options = default;
        if (!Units.TryResolve(parsed, By, FrequencyUnit.Words, out var unit, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 1000, 10, out var top, out problem))
        {
            return false;
        }

        options = (unit, top, parsed.Has(IgnoreCase));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((FrequencyUnit Unit, int Top, bool IgnoreCase) options, string text, SubcommandIo io)
    {
        foreach (var (item, count) in FrequencyCounter.Count(text, options.Unit, options.IgnoreCase).Take(options.Top))
        {
            io.Out.WriteLine($"{item} {count}");
        }

        return ExitCode.Success;
    }
}
