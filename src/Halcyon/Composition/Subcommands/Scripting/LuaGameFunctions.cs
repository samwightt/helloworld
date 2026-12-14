using Halcyon.Domain.Calculation;
using Halcyon.Domain.Cards;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Domain.Text.Brackets;
using Halcyon.Domain.Text.Brainfuck;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that make games and puzzles: the Lua counterparts of <c>cards</c>, <c>sandpile</c>, <c>nonogram</c>, <c>bracket</c>, <c>magic</c> and <c>brainfuck</c>.</summary>
internal static class LuaGameFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("cards", Cards),
        new("magic", args => string.Join('\n', MagicSquare.Render(MagicSquare.Build(CountOr(args, 0, 3))))),
        new("sandpile", args => Sandpile.Render(Sandpile.Settle(Count(args, 0), Count(args, 1)), " .*#")),
        new("nonogram", args => Nonogram.Random(Count(args, 0), Count(args, 1), 0.55, new Random(Seed(args, 2))).Render(Flag(args, 3))),
        new("bracket", Bracket),
        new("queens", args => NQueens.Solution(Count(args, 0), CountOr(args, 1, 1) - 1) is { } solution ? NQueens.Render(solution, 'Q', '.') : throw new ArgumentException("there is no such solution.")),
        new("lightsout", args => LightsOutPresses(Text(args, 0))),
        new("slide", args => SlidingPuzzle.Solve(SlidingPuzzle.Parse(Text(args, 0)))),
        new("mastermind", args => MastermindGame(Text(args, 0), CountOr(args, 1, 6))),
        new("mastermind_score", args => Mastermind.Score(Text(args, 0).ToUpperInvariant(), Text(args, 1).ToUpperInvariant()) is var (exact, misplaced) ? $"{exact} {misplaced}" : null),
        new("roundrobin", RoundRobinFixtures),
        new("minesweeper", args => Minesweeper.Create(CountOr(args, 0, 9), CountOr(args, 1, 9), CountOr(args, 2, 10), new Random(Seed(args, 3))).Render(Flag(args, 4))),
        new("bingo", BingoCards),
        new("nim", args => Nim(args)),
        new("tictactoe", args => string.Join('\n', TicTacToe.Parse(Text(args, 0)).Moves().Select(move => $"{move.Cell} {move.Outcome.ToString().ToLowerInvariant()}"))),
        new("hanoi", args => TowersOfHanoi.Render(TowersOfHanoi.Position(CountOr(args, 0, 3), CountOr(args, 1, 0)), CountOr(args, 0, 3))),
        new("knight", args => KnightsTour.Find(CountOr(args, 0, 8), CountOr(args, 0, 8) - 1, 0) is { } tour ? KnightsTour.Render(tour) : throw new ArgumentException("there is no knight's tour for that board.")),
        new("brainfuck", Brainfuck),
        new("brainfuck_emit", args => BrainfuckEmitter.Emit(Text(args, 0))),
    ];

    private static object? MastermindGame(string secret, int colors)
    {
        var code = Mastermind.Normalize(secret, colors, secret.Length) ?? throw new ArgumentException($"the secret must be letters from A to {(char)('A' + colors - 1)}.");
        return string.Join('\n', Mastermind.Solve(code, colors, code.Length).Select(turn => $"{turn.Guess} {turn.Exact} {turn.Misplaced}"));
    }

    private static object? LightsOutPresses(string board)
    {
        var lights = LightsOut.Parse(board);
        return LightsOut.Solve(lights) is { } presses ? string.Join('\n', LightsOut.Render(lights, presses)) : null;
    }

    private static object? BingoCards(IReadOnlyList<object?> args)
    {
        var (count, calls) = (CountOr(args, 0, 1), CountOr(args, 2, 0));
        if (count is < 1 or > Bingo.MostCards || calls is < 0 or > 75)
        {
            throw new ArgumentException($"cards must be 1 to {Bingo.MostCards} and calls 0 to 75.");
        }

        var random = new Random(Seed(args, 1));
        var cards = Enumerable.Range(0, count).Select(_ => Bingo.Render(Bingo.Card(random))).ToList();
        return string.Join("\n\n", calls > 0 ? [.. cards, string.Join(' ', Bingo.Calls(random).Take(calls))] : cards);
    }

    private static object? RoundRobinFixtures(IReadOnlyList<object?> args)
    {
        var entrants = Text(args, 0).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        var rounds = RoundRobin.Schedule(entrants, Flag(args, 1));
        return string.Join('\n', rounds.Select((round, index) =>
            $"Round {index + 1}\n" + string.Join('\n', round.Matches.Select(match => $"  {match.Home} vs {match.Away}").Concat(round.Rest is { } rest ? [$"  {rest} (bye)"] : []))));
    }

    private static object? Brainfuck(IReadOnlyList<object?> args)
    {
        try
        {
            return BrainfuckInterpreter.Run(Text(args, 0), TextOr(args, 1, string.Empty), CountOr(args, 2, 10_000_000));
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Cards(IReadOnlyList<object?> args)
    {
        var ascii = Flag(args, 3);
        var hands = Deck.Deal(new Random(Seed(args, 2)), CountOr(args, 0, 1), CountOr(args, 1, 5));
        return string.Join('\n', hands.Select(hand => string.Join(' ', hand.Select(card => card.Show(ascii)))));
    }

    private static object? Bracket(IReadOnlyList<object?> args)
    {
        var entrants = Text(args, 0).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        if (args.Count > 1 && args[1] is not null)
        {
            var random = new Random(Count(args, 1));
            entrants = entrants.OrderBy(_ => random.Next()).ToList();
        }

        return string.Join('\n', TournamentBracket.Render(entrants));
    }


    private static string Nim(IReadOnlyList<object?> args)
    {
        var heaps = WholeWords(args, 0, "a heap size");
        return string.Join('\n', NimGame.WinningMoves(heaps, Flag(args, 1)).Select(move => $"take {move.Take} from heap {move.Heap}"));
    }
}
