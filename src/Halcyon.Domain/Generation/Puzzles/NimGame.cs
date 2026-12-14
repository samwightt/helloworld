namespace Halcyon.Domain.Generation.Puzzles;

/// <summary>The game of Nim: players take any number of objects from one heap in turn; the player who takes the last object wins (normal play) or loses (misère play).</summary>
internal static class NimGame
{
    /// <summary>The most heaps accepted.</summary>
    public const int MostHeaps = 20;

    /// <summary>The largest heap accepted.</summary>
    public const int MostObjects = 1_000_000_000;

    /// <summary>A move: take objects from one heap.</summary>
    /// <param name="Heap">The heap, counted from 1 in the order given.</param>
    /// <param name="Take">How many to take, at least 1.</param>
    /// <param name="Remaining">How many are left in that heap afterwards.</param>
    public readonly record struct Move(int Heap, int Take, int Remaining);

    /// <summary>Gets the nim-sum: the exclusive-or of the heap sizes.</summary>
    /// <param name="heaps">The heap sizes.</param>
    /// <returns>The nim-sum; zero means the player to move is losing in normal play.</returns>
    public static int NimSum(IEnumerable<int> heaps) => heaps.Aggregate(0, (sum, heap) => sum ^ heap);

    /// <summary>Says whether the player about to move wins with perfect play.</summary>
    /// <param name="heaps">The heap sizes, each 0 to <see cref="MostObjects" />.</param>
    /// <param name="misere"><see langword="true" /> when taking the last object loses.</param>
    /// <returns><see langword="true" /> when the player to move can force a win.</returns>
    /// <exception cref="ArgumentException">There are too many heaps or one is out of range.</exception>
    public static bool FirstPlayerWins(IReadOnlyList<int> heaps, bool misere)
    {
        Check(heaps);
        return !IsLosingForMover(heaps, misere);
    }

    /// <summary>Lists every move that leaves the opponent in a lost position.</summary>
    /// <param name="heaps">The heap sizes, each 0 to <see cref="MostObjects" />.</param>
    /// <param name="misere"><see langword="true" /> when taking the last object loses.</param>
    /// <returns>The winning moves in heap order, largest take first within a heap; empty when the position is lost.</returns>
    /// <exception cref="ArgumentException">There are too many heaps or one is out of range.</exception>
    public static IReadOnlyList<Move> WinningMoves(IReadOnlyList<int> heaps, bool misere)
    {
        Check(heaps);
        var moves = new List<Move>();
        for (var index = 0; index < heaps.Count; index++)
        {
            // Only the heap size that makes the nim-sum zero (or, in the misère endgame, the right parity) can win, so test candidates cheaply.
            var candidates = new HashSet<int> { heaps[index] ^ NimSum(heaps), 0, 1 };
            foreach (var remaining in candidates.Where(size => size >= 0 && size < heaps[index]).OrderBy(size => size))
            {
                var after = heaps.ToArray();
                after[index] = remaining;
                if (IsLosingForMover(after, misere))
                {
                    moves.Add(new Move(index + 1, heaps[index] - remaining, remaining));
                }
            }
        }

        return moves;
    }

    private static void Check(IReadOnlyList<int> heaps)
    {
        ArgumentNullException.ThrowIfNull(heaps);
        if (heaps.Count > MostHeaps || heaps.Any(heap => heap is < 0 or > MostObjects))
        {
            throw new ArgumentException($"Give at most {MostHeaps} heaps of 0 to {MostObjects} objects.", nameof(heaps));
        }
    }

    private static bool IsLosingForMover(IReadOnlyList<int> heaps, bool misere) =>
        misere && heaps.All(heap => heap <= 1) ? heaps.Count(heap => heap == 1) % 2 == 1 : NimSum(heaps) == 0;
}
