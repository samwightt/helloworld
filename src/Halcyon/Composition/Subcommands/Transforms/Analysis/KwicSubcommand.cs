using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Concordance;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon kwic</c>: a keyword-in-context concordance, listing every occurrence of a word with its surroundings, the keywords lined up in a column.</summary>
internal sealed class KwicSubcommand : TextInputSubcommand<(string Word, int Width, bool IgnoreCase)>
{
    private const string Word = "--word";
    private const string Width = "--width";
    private const string IgnoreCase = "--ignore-case";

    /// <inheritdoc />
    public override string Name => "kwic";

    /// <inheritdoc />
    public override string Summary => "Show every occurrence of a word with its context, keywords lined up (a concordance).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon kwic {Word} <word> [<file> | -] [{Width} <chars>] [{IgnoreCase}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Word, Width];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [IgnoreCase];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Word, int Width, bool IgnoreCase) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Word, out var word) || word.Length == 0 || word.Any(char.IsWhiteSpace))
        {
            problem = $"{Word} needs one word, with no spaces.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Width, 0, 200, 30, out var width, out problem))
        {
            return false;
        }

        options = (word, width, parsed.Has(IgnoreCase));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Word, int Width, bool IgnoreCase) options, string text, SubcommandIo io)
    {
        var lines = KeywordInContext.Find(text, options.Word, options.Width, options.IgnoreCase);
        foreach (var line in lines)
        {
            io.Out.WriteLine(line);
        }

        return lines.Count == 0 ? ExitCode.Failure : ExitCode.Success;
    }
}
