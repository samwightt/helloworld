using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon fuzzy</c>: lists the lines of a file or standard input that are closest to a query by edit distance (typo-tolerant search),
/// nearest first.
/// </summary>
internal sealed class FuzzySubcommand : TextInputSubcommand<(string Query, int Top, int MaxDistance, bool IgnoreCase, bool Scores)>
{
    private const string To = "--to";
    private const string Top = "--top";
    private const string Within = "--within";
    private const string IgnoreCase = "--ignore-case";
    private const string Scores = "--scores";

    /// <inheritdoc />
    public override string Name => "fuzzy";

    /// <inheritdoc />
    public override string Summary => "List the lines closest to a query by edit distance (typo-tolerant search).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon fuzzy {To} <query> [<file> | -] [{Top} <n>] [{Within} <distance>] [{IgnoreCase}] [{Scores}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [To, Top, Within];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [IgnoreCase, Scores];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Query, int Top, int MaxDistance, bool IgnoreCase, bool Scores) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(To, out var query))
        {
            problem = $"{To} <query> is required.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Top, 1, 1000, 5, out var top, out problem)
            || !parsed.TryGetBoundedNumber(Within, 0, 1000, 3, out var within, out problem))
        {
            return false;
        }

        options = (query, top, within, parsed.Has(IgnoreCase), parsed.Has(Scores));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Query, int Top, int MaxDistance, bool IgnoreCase, bool Scores) options, string text, SubcommandIo io)
    {
        var lines = text.Split('\n').Select(line => line.TrimEnd('\r'));
        var ranked = FuzzyMatcher.Rank(lines, options.Query, options.MaxDistance, options.IgnoreCase).Take(options.Top).ToArray();
        foreach (var (line, distance) in ranked)
        {
            io.Out.WriteLine(options.Scores ? $"{distance} {line}" : line);
        }

        return ranked.Length == 0 ? ExitCode.Failure : ExitCode.Success;
    }
}
