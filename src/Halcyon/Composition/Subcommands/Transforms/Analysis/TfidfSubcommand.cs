using System.Globalization;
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
        var chunks = (options.Paragraphs
            ? text.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            : text.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries))
            .Select(chunk => chunk.Trim()).Where(chunk => TermWeights.Tokenize(chunk).Count > 0).ToList();
        if (chunks.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give some text with words in it.");
        }

        var weights = TermWeights.Create([.. chunks.Select(chunk => TermWeights.Tokenize(chunk))]);
        if (options.Query is { } query)
        {
            foreach (var (document, similarity) in weights.Rank(TermWeights.Tokenize(query)).Take(options.Top))
            {
                io.Out.WriteLine($"{similarity.ToString("0.000", CultureInfo.InvariantCulture)}  {document + 1}: {Preview(chunks[document])}");
            }

            return ExitCode.Success;
        }

        for (var document = 0; document < chunks.Count; document++)
        {
            var terms = weights.TopTerms(document, options.Top).Select(term => $"{term.Term} ({term.Weight.ToString("0.000", CultureInfo.InvariantCulture)})");
            io.Out.WriteLine($"{document + 1}: {string.Join(", ", terms)}");
        }

        return ExitCode.Success;
    }

    private static string Preview(string chunk)
    {
        var single = string.Join(' ', chunk.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return single.Length <= 60 ? single : single[..57] + "...";
    }
}
