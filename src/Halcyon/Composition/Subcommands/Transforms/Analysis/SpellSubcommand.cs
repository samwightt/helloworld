using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Spelling;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon spell</c>: checks the words of a file or standard input against a dictionary (<c>--dict</c>, one word per line or whitespace-separated)
/// and reports each unknown word with its position and the closest dictionary words, like a spell checker for the command line.
/// </summary>
internal sealed class SpellSubcommand : TextInputSubcommand<(string Dictionary, int Suggestions, bool WordsOnly)>
{
    private const string Dict = "--dict";
    private const string Suggestions = "--suggestions";
    private const string WordsOnly = "--words-only";

    /// <inheritdoc />
    public override string Name => "spell";

    /// <inheritdoc />
    public override string Summary => "Check a text against a dictionary and suggest corrections.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon spell {Dict} <wordlist> [<file> | -] [{Suggestions} <n>] [{WordsOnly}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Dict, Suggestions];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [WordsOnly];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Dictionary, int Suggestions, bool WordsOnly) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Dict, out var dictionary))
        {
            problem = $"{Dict} <wordlist> is required.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Suggestions, 0, 10, 3, out var suggestions, out problem))
        {
            return false;
        }

        options = (dictionary, suggestions, parsed.Has(WordsOnly));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Dictionary, int Suggestions, bool WordsOnly) options, string text, SubcommandIo io)
    {
        if (!SubcommandInput.TryRead(Name, io, options.Dictionary, out var dictionaryText))
        {
            return ExitCode.Failure;
        }

        var checker = new SpellChecker(dictionaryText.Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
        if (checker.DictionarySize == 0)
        {
            io.Error.WriteLine($"halcyon spell: the dictionary '{options.Dictionary}' has no words.");
            return ExitCode.Failure;
        }

        var misspellings = checker.Check(text, options.Suggestions);
        if (options.WordsOnly)
        {
            foreach (var word in misspellings.Select(misspelling => misspelling.Word).Distinct())
            {
                io.Out.WriteLine(word);
            }
        }
        else
        {
            foreach (var misspelling in misspellings)
            {
                var hint = misspelling.Suggestions.Count == 0 ? string.Empty : $" -> {string.Join(", ", misspelling.Suggestions)}";
                io.Out.WriteLine($"{misspelling.Line}:{misspelling.Column}: {misspelling.Word}{hint}");
            }
        }

        return misspellings.Count == 0 ? ExitCode.Success : ExitCode.Failure;
    }
}
