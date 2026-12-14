using System.Text;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>A noughts-and-crosses position and a perfect-play solver: every legal move is scored by exhaustive minimax.</summary>
internal sealed class TicTacToe
{
    private static readonly int[][] Lines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8], [0, 3, 6], [1, 4, 7], [2, 5, 8], [0, 4, 8], [2, 4, 6],
    ];

    private readonly char[] _cells;

    private TicTacToe(char[] cells) => _cells = cells;

    /// <summary>What perfect play leads to for the player about to move.</summary>
    public enum Outcome
    {
        /// <summary>The mover can force a win.</summary>
        Win,

        /// <summary>Best play from both sides ends in a draw.</summary>
        Draw,

        /// <summary>The opponent can force a win.</summary>
        Lose,
    }

    /// <summary>One legal move and what perfect play makes of it.</summary>
    /// <param name="Cell">The square, 1 to 9, numbered left to right and top to bottom.</param>
    /// <param name="Outcome">How the game ends for the mover if both sides play perfectly afterwards.</param>
    public readonly record struct Move(int Cell, Outcome Outcome);

    /// <summary>Gets the player to move: X when both have played equally often, otherwise O.</summary>
    public char ToMove => _cells.Count(cell => cell == 'X') == _cells.Count(cell => cell == 'O') ? 'X' : 'O';

    /// <summary>Gets the winner, or <see langword="null" /> when nobody has three in a row.</summary>
    public char? Winner => WinnerOf(_cells);

    /// <summary>Gets a value saying whether the board is full.</summary>
    public bool IsFull => !_cells.Contains('.');

    /// <summary>Parses a position from nine characters (rows joined, any whitespace ignored): <c>X</c>, <c>O</c> and <c>.</c> (or <c>-</c> or <c>_</c>) for empty.</summary>
    /// <param name="text">The board.</param>
    /// <returns>The position.</returns>
    /// <exception cref="FormatException">There are not nine squares, a character is not one of those, the counts of X and O could not arise in play, or both players have won.</exception>
    public static TicTacToe Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var cells = text.Where(character => !char.IsWhiteSpace(character)).Select(character => char.ToUpperInvariant(character) is '-' or '_' ? '.' : char.ToUpperInvariant(character)).ToArray();
        if (cells.Length != 9 || cells.Any(cell => cell is not ('X' or 'O' or '.')))
        {
            throw new FormatException("A board is nine squares of X, O or . (empty).");
        }

        int x = cells.Count(cell => cell == 'X'), o = cells.Count(cell => cell == 'O');
        if (x != o && x != o + 1)
        {
            throw new FormatException("X moves first, so there must be as many X as O, or one more.");
        }

        var board = new TicTacToe(cells);
        var xWins = Lines.Any(line => line.All(index => cells[index] == 'X'));
        var oWins = Lines.Any(line => line.All(index => cells[index] == 'O'));
        if ((xWins && oWins) || (xWins && x == o) || (oWins && x > o))
        {
            throw new FormatException("That position could not arise in a real game.");
        }

        return board;
    }

    /// <summary>Scores every legal move for the player to move; empty when the game is over.</summary>
    /// <returns>The moves in square order.</returns>
    public IReadOnlyList<Move> Moves()
    {
        if (Winner is not null || IsFull)
        {
            return [];
        }

        var player = ToMove;
        var moves = new List<Move>();
        for (var index = 0; index < 9; index++)
        {
            if (_cells[index] != '.')
            {
                continue;
            }

            var after = (char[])_cells.Clone();
            after[index] = player;
            moves.Add(new Move(index + 1, ToOutcome(Score(after, player == 'X' ? 'O' : 'X'), player)));
        }

        return moves;
    }

    /// <summary>Draws the board as three rows.</summary>
    /// <returns>The rows, joined by newlines, with spaces between the squares.</returns>
    public string Render()
    {
        var builder = new StringBuilder();
        for (var row = 0; row < 3; row++)
        {
            builder.Append(string.Join(' ', _cells.Skip(row * 3).Take(3))).Append(row < 2 ? "\n" : string.Empty);
        }

        return builder.ToString();
    }

    private static char? WinnerOf(char[] cells) =>
        Lines.Where(line => cells[line[0]] != '.' && line.All(index => cells[index] == cells[line[0]])).Select(line => (char?)cells[line[0]]).FirstOrDefault();

    // Returns 1 when X wins with best play, -1 when O does, 0 for a draw; 'next' is who moves in the given cells.
    private static int Score(char[] cells, char next)
    {
        if (WinnerOf(cells) is { } winner)
        {
            return winner == 'X' ? 1 : -1;
        }

        if (!cells.Contains('.'))
        {
            return 0;
        }

        var best = next == 'X' ? -2 : 2;
        for (var index = 0; index < 9; index++)
        {
            if (cells[index] != '.')
            {
                continue;
            }

            cells[index] = next;
            var score = Score(cells, next == 'X' ? 'O' : 'X');
            cells[index] = '.';
            best = next == 'X' ? Math.Max(best, score) : Math.Min(best, score);
        }

        return best;
    }

    private static Outcome ToOutcome(int score, char mover) => score == 0 ? Outcome.Draw : (score > 0) == (mover == 'X') ? Outcome.Win : Outcome.Lose;
}
