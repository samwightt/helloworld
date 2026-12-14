using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Wordle;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon wordle</c>: a Wordle helper. Given the clues so far (<c>--guess crane=bybbg</c>) it lists the words of a word list that are still
/// possible and can suggest the best next guess; with <c>--score</c> and <c>--answer</c> it acts as the referee and scores one guess.
/// </summary>
internal sealed class WordleSubcommand : TextInputSubcommand<(IReadOnlyList<(string Guess, string Pattern)> Clues, string? Score, string? Answer, int Top, bool Suggest)>
{
    private const string Guess = "--guess";
    private const string Score = "--score";
    private const string Answer = "--answer";
    private const string Top = "--top";
    private const string Suggest = "--suggest";

    /// <inheritdoc />
    public override string Name => "wordle";

    /// <inheritdoc />
    public override string Summary => "Wordle helper: narrow a word list by clues, suggest a guess, or score a guess.";

    /// <inheritdoc />
    public override string Usage =>
        $"Usage: halcyon wordle [<wordlist> | -] [{Guess} <word>=<g|y|b pattern>]... [{Top} <n>] [{Suggest}]  |  halcyon wordle {Score} <guess> {Answer} <word>";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Score, Answer, Top];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Suggest];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Guess];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (IReadOnlyList<(string Guess, string Pattern)> Clues, string? Score, string? Answer, int Top, bool Suggest) options, out string? problem)
    {
        options = default;
        var clues = new List<(string, string)>();
        foreach (var raw in parsed.GetAll(Guess))
        {
            var parts = raw.Split('=');
            if (parts.Length != 2 || parts[0].Length == 0 || parts[0].Length != parts[1].Length || parts[1].Any(c => "gybGYB".IndexOf(c) < 0))
            {
                problem = $"{Guess} needs a word and a pattern of g, y and b of the same length, such as {Guess} crane=bybbg (not '{raw}').";
                return false;
            }

            clues.Add((parts[0].ToLowerInvariant(), parts[1].ToLowerInvariant()));
        }

        parsed.TryGet(Score, out var score);
        parsed.TryGet(Answer, out var answer);
        if ((score is null) != (answer is null) || (score is not null && clues.Count > 0))
        {
            problem = $"{Score} and {Answer} go together, and cannot be combined with {Guess}.";
            return false;
        }

        if (score is not null && score.Length != answer!.Length)
        {
            problem = $"{Score} and {Answer} must be words of the same length.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Top, 1, 10_000, 20, out var top, out problem))
        {
            return false;
        }

        options = (clues, score, answer, top, parsed.Has(Suggest));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((IReadOnlyList<(string Guess, string Pattern)> Clues, string? Score, string? Answer, int Top, bool Suggest) options, string text, SubcommandIo io)
    {
        if (options.Score is not null)
        {
            io.Out.WriteLine(WordleFeedback.Score(options.Score, options.Answer!));
            return ExitCode.Success;
        }

        var words = text.Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var candidates = WordleSolver.Candidates(words, options.Clues);
        if (options.Suggest && WordleSolver.Suggest(candidates) is { } best)
        {
            io.Out.WriteLine($"best guess: {best}");
        }

        foreach (var word in candidates.Take(options.Top))
        {
            io.Out.WriteLine(word);
        }

        if (candidates.Count > options.Top)
        {
            io.Out.WriteLine($"... and {candidates.Count - options.Top} more");
        }

        return candidates.Count == 0 ? ExitCode.Failure : ExitCode.Success;
    }
}
