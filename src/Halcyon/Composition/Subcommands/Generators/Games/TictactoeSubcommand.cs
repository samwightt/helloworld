using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary><c>halcyon tictactoe</c>: analyses a noughts-and-crosses position and scores every move under perfect play.</summary>
internal sealed class TictactoeSubcommand : ISubcommand
{
    /// <inheritdoc />
    public string Name => "tictactoe";

    /// <inheritdoc />
    public string Summary => "Analyse a noughts-and-crosses position: what every move leads to under perfect play.";

    /// <inheritdoc />
    public string Usage => "Usage: halcyon tictactoe [<board>]   (nine squares of X, O and . for empty, e.g. XO.X..O.. or three rows; no board means a new game)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        TicTacToe board;
        try
        {
            board = TicTacToe.Parse(parsed.Positionals.Count == 0 ? "........." : string.Concat(parsed.Positionals));
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        io.Out.WriteLine(board.Render());
        if (board.Winner is { } winner)
        {
            io.Out.WriteLine($"{winner} has won");
            return ExitCode.Success;
        }

        if (board.IsFull)
        {
            io.Out.WriteLine("drawn");
            return ExitCode.Success;
        }

        io.Out.WriteLine($"{board.ToMove} to move");
        var moves = board.Moves();
        var best = moves.Min(move => move.Outcome);
        foreach (var move in moves)
        {
            io.Out.WriteLine($"  square {move.Cell}: {move.Outcome.ToString().ToLowerInvariant()}{(move.Outcome == best ? " *" : string.Empty)}");
        }

        io.Out.WriteLine($"perfect play: {board.ToMove} can {(best == TicTacToe.Outcome.Win ? "force a win" : best == TicTacToe.Outcome.Draw ? "force a draw" : "not avoid losing")} (* marks the best moves)");
        return ExitCode.Success;
    }
}
