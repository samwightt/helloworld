using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class NimGameTests
{
    // Exhaustive search used to check the nim-sum shortcuts on small positions: true when the player to move wins.
    private static bool Wins(int[] heaps, bool misere)
    {
        if (heaps.All(heap => heap == 0))
        {
            return misere;
        }

        for (var index = 0; index < heaps.Length; index++)
        {
            for (var remaining = 0; remaining < heaps[index]; remaining++)
            {
                var after = (int[])heaps.Clone();
                after[index] = remaining;
                if (!Wins(after, misere))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static TheoryData<bool> Modes() => [false, true];

    [Theory]
    [MemberData(nameof(Modes))]
    public void TheShortcutsAgreeWithExhaustiveSearchOnEverySmallPosition(bool misere)
    {
        for (var a = 0; a <= 4; a++)
        {
            for (var b = 0; b <= 4; b++)
            {
                for (var c = 0; c <= 4; c++)
                {
                    int[] heaps = [a, b, c];

                    Assert.Equal(Wins(heaps, misere), NimGame.FirstPlayerWins(heaps, misere));
                    var expected = new List<NimGame.Move>();
                    for (var index = 0; index < 3; index++)
                    {
                        for (var remaining = 0; remaining < heaps[index]; remaining++)
                        {
                            var after = (int[])heaps.Clone();
                            after[index] = remaining;
                            if (!Wins(after, misere))
                            {
                                expected.Add(new NimGame.Move(index + 1, heaps[index] - remaining, remaining));
                            }
                        }
                    }

                    Assert.Equal(expected.OrderBy(move => move.Heap).ThenByDescending(move => move.Take), NimGame.WinningMoves(heaps, misere));
                }
            }
        }
    }

    [Fact]
    public void NimSumIsTheExclusiveOr() => Assert.Equal(2, NimGame.NimSum([3, 4, 5]));

    [Fact]
    public void TheClassicPositionHasOneWinningMove() =>
        Assert.Equal([new NimGame.Move(1, 2, 1)], NimGame.WinningMoves([3, 4, 5], false));

    [Fact]
    public void ABalancedPositionIsLost()
    {
        Assert.False(NimGame.FirstPlayerWins([1, 2, 3], false));
        Assert.Empty(NimGame.WinningMoves([1, 2, 3], false));
    }

    [Fact]
    public void HugeHeapsAreInstant() => Assert.Single(NimGame.WinningMoves([NimGame.MostObjects, 12345], false));

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentException>(() => NimGame.FirstPlayerWins([-1], false));
        Assert.Throws<ArgumentException>(() => NimGame.WinningMoves(new int[NimGame.MostHeaps + 1], false));
        Assert.Throws<ArgumentException>(() => NimGame.FirstPlayerWins([NimGame.MostObjects + 1], true));
    }
}
