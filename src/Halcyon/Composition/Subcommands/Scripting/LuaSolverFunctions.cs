using Halcyon.Domain.Ciphers;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Domain.Text.Boggle;
using Halcyon.Domain.Text.Spelling;
using Halcyon.Domain.Text.Wordle;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that solve or check against a word list or a language model: the Lua counterparts of <c>crack</c>, <c>wordle</c>, <c>boggle</c> and <c>spell</c>.</summary>
internal static class LuaSolverFunctions
{
    private static readonly char[] Whitespace = [' ', '\t', '\r', '\n'];

    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("crack", Crack),
        new("wordle", Wordle),
        new("wordle_score", args => WordleFeedback.Score(Text(args, 0), Text(args, 1))),
        new("boggle", Boggle),
        new("spell", Spell),
        new("sudoku_solve", SudokuSolve),
        new("maze_solve", MazeSolve),
        new("nonogram_solve", NonogramSolve),
    ];

    private static object? SudokuSolve(IReadOnlyList<object?> args) =>
        Try(() => SudokuSolver.Solve(SudokuSolver.Parse(Text(args, 0))).Solution) is { } solution
            ? Sudoku.Render(solution)
            : throw new ArgumentException("this puzzle has no solution.");

    private static object? NonogramSolve(IReadOnlyList<object?> args) =>
        Try(() => NonogramSolver.Solve(NonogramClues.Parse(Text(args, 0))).Picture) is { } picture
            ? Nonogram.FromPicture(picture).Render(true)
            : throw new ArgumentException("this puzzle has no solution.");

    private static object? MazeSolve(IReadOnlyList<object?> args) =>
        Try(() => MazeSolver.Solve(Text(args, 0))) ?? throw new ArgumentException("there is no way from the way in to the way out.");

    private static object? Crack(IReadOnlyList<object?> args)
    {
        var text = Text(args, 0);
        return TextOr(args, 1, "shift").ToLowerInvariant() switch
        {
            "shift" => new ShiftCipher(CipherBreaker.RankShifts(text)[0].Shift).Decode(text),
            "vigenere" => new VigenereCipher(Try(() => CipherBreaker.FindVigenereKey(text, 12))).Decode(text),
            var other => throw new ArgumentException($"unknown method '{other}'. Choose one of: shift, vigenere."),
        };
    }

    private static object? Wordle(IReadOnlyList<object?> args)
    {
        var clues = Text(args, 1).Split(Whitespace, StringSplitOptions.RemoveEmptyEntries).Select(clue =>
        {
            var parts = clue.Split('=');
            return parts.Length == 2 && parts[0].Length == parts[1].Length && parts[1].All(c => "gybGYB".Contains(c))
                ? (parts[0].ToLowerInvariant(), parts[1].ToLowerInvariant())
                : throw new ArgumentException($"clue '{clue}' must look like crane=bybbg.");
        }).ToArray();
        return string.Join('\n', WordleSolver.Candidates(Text(args, 0).Split(Whitespace, StringSplitOptions.RemoveEmptyEntries), clues));
    }

    private static object? Boggle(IReadOnlyList<object?> args)
    {
        var minimum = args.Count > 2 && args[2] is not null ? Count(args, 2) : 3;
        return string.Join('\n', Try(() => BoggleBoard.Parse(Text(args, 0))).Solve(Text(args, 1).Split(Whitespace, StringSplitOptions.RemoveEmptyEntries), minimum));
    }

    private static object? Spell(IReadOnlyList<object?> args)
    {
        var suggestions = args.Count > 2 && args[2] is not null ? Count(args, 2) : 3;
        var checker = new SpellChecker(Text(args, 1).Split(Whitespace, StringSplitOptions.RemoveEmptyEntries));
        return string.Join('\n', checker.Check(Text(args, 0), suggestions).Select(m =>
            $"{m.Line}:{m.Column}: {m.Word}{(m.Suggestions.Count == 0 ? string.Empty : " -> " + string.Join(", ", m.Suggestions))}"));
    }

    private static T Try<T>(Func<T> action)
    {
        try
        {
            return action();
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException)
        {
            throw new ArgumentException(failure.Message);
        }
    }
}
