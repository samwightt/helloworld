using System.Text;

namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>One move in the Towers of Hanoi: a disk travelling from one peg to another.</summary>
/// <param name="Disk">The disk moved, 1 for the smallest.</param>
/// <param name="From">The peg it leaves, 0 to 2.</param>
/// <param name="To">The peg it lands on, 0 to 2.</param>
internal readonly record struct HanoiMove(int Disk, int From, int To);

/// <summary>The Towers of Hanoi puzzle: the shortest solution, the position after any number of moves, and a drawing of it.</summary>
internal static class TowersOfHanoi
{
    /// <summary>The fewest disks accepted.</summary>
    public const int MinimumDisks = 1;

    /// <summary>The most disks accepted; 16 disks need 65,535 moves.</summary>
    public const int MaximumDisks = 16;

    /// <summary>The peg names, in order.</summary>
    public const string PegNames = "ABC";

    /// <summary>Counts the moves of the shortest solution.</summary>
    /// <param name="disks">The number of disks, <see cref="MinimumDisks" /> to <see cref="MaximumDisks" />.</param>
    /// <returns>2 to the power <paramref name="disks" />, minus one.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="disks" /> is out of range.</exception>
    public static long MoveCount(int disks)
    {
        Validate(disks);
        return (1L << disks) - 1;
    }

    /// <summary>Solves the puzzle, moving the whole tower from the first peg to the last.</summary>
    /// <param name="disks">The number of disks, <see cref="MinimumDisks" /> to <see cref="MaximumDisks" />.</param>
    /// <returns>The shortest sequence of moves.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="disks" /> is out of range.</exception>
    public static IReadOnlyList<HanoiMove> Solve(int disks)
    {
        Validate(disks);
        var moves = new List<HanoiMove>((int)MoveCount(disks));
        Move(disks, 0, 2, 1, moves);
        return moves;
    }

    /// <summary>Plays the first moves of the solution.</summary>
    /// <param name="disks">The number of disks.</param>
    /// <param name="steps">How many moves to play, 0 up to <see cref="MoveCount" />.</param>
    /// <returns>The three pegs, each listing its disks from the bottom up.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="disks" /> or <paramref name="steps" /> is out of range.</exception>
    public static IReadOnlyList<IReadOnlyList<int>> Position(int disks, long steps)
    {
        var moves = Solve(disks);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, moves.Count);
        var pegs = new List<int>[] { [.. Enumerable.Range(1, disks).Reverse()], [], [] };
        foreach (var move in moves.Take((int)steps))
        {
            pegs[move.From].RemoveAt(pegs[move.From].Count - 1);
            pegs[move.To].Add(move.Disk);
        }

        return pegs;
    }

    /// <summary>Draws a position, the pegs side by side with the disks as bars of <c>=</c>.</summary>
    /// <param name="pegs">The three pegs, each listing its disks from the bottom up.</param>
    /// <param name="disks">The total number of disks, which sets the drawing's size.</param>
    /// <returns>The picture, a row per level then the base and peg names, without a final newline.</returns>
    public static string Render(IReadOnlyList<IReadOnlyList<int>> pegs, int disks)
    {
        var width = 2 * disks + 1;
        var lines = new List<string>();
        for (var level = disks - 1; level >= 0; level--)
        {
            lines.Add(string.Join(' ', pegs.Select(peg => Cell(level < peg.Count ? peg[level] : 0, disks, width))).TrimEnd());
        }

        lines.Add(string.Join(' ', pegs.Select(_ => new string('-', width))));
        lines.Add(string.Join(' ', PegNames.Select(name => new string(' ', disks) + name + new string(' ', disks))).TrimEnd());
        return string.Join('\n', lines);
    }

    private static string Cell(int disk, int disks, int width)
    {
        var bar = disk == 0 ? "|" : new string('=', 2 * disk + 1);
        var padding = new string(' ', (width - bar.Length) / 2);
        return new StringBuilder().Append(padding).Append(bar).Append(padding).ToString();
    }

    private static void Move(int disks, int from, int to, int spare, List<HanoiMove> moves)
    {
        if (disks == 0)
        {
            return;
        }

        Move(disks - 1, from, spare, to, moves);
        moves.Add(new HanoiMove(disks, from, to));
        Move(disks - 1, spare, to, from, moves);
    }

    private static void Validate(int disks)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(disks, MinimumDisks);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(disks, MaximumDisks);
    }
}
