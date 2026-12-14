using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Boggle;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon boggle</c>: plays Boggle against a word list read from a file or standard input: it makes a board (random, or given with
/// <c>--board</c>) and lists every word of the list that can be found on it.
/// </summary>
internal sealed class BoggleSubcommand : TextInputSubcommand<(string? Board, int Size, int Seed, int MinLength, bool WordsOnly)>
{
    private const string Board = "--board";
    private const string Size = "--size";
    private const string Seed = "--seed";
    private const string MinLength = "--min-length";
    private const string WordsOnly = "--words-only";

    /// <inheritdoc />
    public override string Name => "boggle";

    /// <inheritdoc />
    public override string Summary => "Make a Boggle board and list the words of a word list that can be found on it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon boggle [<wordlist> | -] [{Board} <letters> | {Size} <n> [{Seed} <n>]] [{MinLength} <n>] [{WordsOnly}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Board, Size, Seed, MinLength];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [WordsOnly];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string? Board, int Size, int Seed, int MinLength, bool WordsOnly) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, BoggleBoard.MinimumSize, BoggleBoard.MaximumSize, 4, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !parsed.TryGetBoundedNumber(MinLength, 1, 50, 3, out var minLength, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Board, out _) && (parsed.TryGet(Size, out _) || parsed.TryGet(Seed, out _)))
        {
            problem = $"{Board} cannot be combined with {Size} or {Seed}.";
            return false;
        }

        options = (parsed.TryGet(Board, out var board) ? board : null, size, seed, minLength, parsed.Has(WordsOnly));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string? Board, int Size, int Seed, int MinLength, bool WordsOnly) options, string text, SubcommandIo io)
    {
        var words = text.Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        BoggleBoard board;
        try
        {
            board = options.Board is null ? BoggleBoard.Random(options.Size, words, new Random(options.Seed)) : BoggleBoard.Parse(options.Board);
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException)
        {
            io.Error.WriteLine($"halcyon boggle: {failure.Message}");
            return ExitCode.Failure;
        }

        if (!options.WordsOnly)
        {
            foreach (var row in board.Render())
            {
                io.Out.WriteLine(row);
            }

            io.Out.WriteLine();
        }

        foreach (var word in board.Solve(words, options.MinLength))
        {
            io.Out.WriteLine(word);
        }

        return ExitCode.Success;
    }
}
