using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon tfidf</c>: splits a file or standard input into documents (lines or paragraphs) and lists each one's most
/// characteristic words by TF-IDF, or ranks the documents against a query.
/// </summary>
internal sealed class TfidfSubcommand : TextInputSubcommand<(bool Paragraphs, int Top, string? Query)>
{
    private const string By = "--by";
    private const string Top = "--top";
    private const string Query = "--query";

    private static readonly NamedChoices<bool> Units = new("unit", ("lines", false), ("paragraphs", true));

    /// <inheritdoc />
    public override string Name => "tfidf";

    /// <inheritdoc />
    public override string Summary => "Find each line's or paragraph's most characteristic words (TF-IDF), or rank them against a query.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon tfidf [<file> | -] [{By} {Units.Usage}] [{Top} <n>] [{Query} <words>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [By, Top, Query];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Paragraphs, int Top, string? Query) options, out string? problem)
    {
        options = default;
        if (!Units.TryResolve(parsed, By, false, out var paragraphs, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 50, 5, out var top, out problem))
        {
            return false;
        }

        parsed.TryGet(Query, out var query);
        options = (paragraphs, top, query);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Paragraphs, int Top, string? Query) options, string text, SubcommandIo io)
    {
        try
        {
            foreach (var line in TermWeights.Report(text, options.Paragraphs, options.Top, options.Query))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
