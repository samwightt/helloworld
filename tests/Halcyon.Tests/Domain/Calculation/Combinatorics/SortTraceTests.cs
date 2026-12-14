using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class SortTraceTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EveryAlgorithmEndsSorted(int which)
    {
        int[] values = [9, -3, 7, 7, 0, 12, -3, 4];

        var result = SortTrace.Sort((SortTrace.Algorithm)which, values);

        Assert.Equal(values.Order(), result.Passes[^1].State);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void SortedInputNeedsNoPasses(int which)
    {
        var result = SortTrace.Sort((SortTrace.Algorithm)which, [1, 2, 3]);

        Assert.Empty(result.Passes);
        Assert.Equal(0, result.Swaps);
    }

    [Fact]
    public void BubbleSortCountsKnownWork()
    {
        var result = SortTrace.Sort(SortTrace.Algorithm.Bubble, [5, 2, 4, 1]);

        Assert.Equal(6, result.Comparisons);
        Assert.Equal(5, result.Swaps);
        Assert.Equal([[2, 4, 1, 5], [2, 1, 4, 5], [1, 2, 4, 5]], result.Passes.Select(pass => pass.State.ToArray()));
    }

    [Fact]
    public void InsertionSortCountsMovesAsSwaps()
    {
        var result = SortTrace.Sort(SortTrace.Algorithm.Insertion, [5, 2, 4, 1]);

        Assert.Equal(5, result.Swaps);
        Assert.Equal("insert 1: moved 3 places", result.Passes[^1].Note);
    }

    [Fact]
    public void SelectionSortSwapsAtMostOncePerPosition()
    {
        var result = SortTrace.Sort(SortTrace.Algorithm.Selection, [3, 2, 1]);

        Assert.Equal(3, result.Comparisons);
        Assert.Equal(1, result.Swaps);
    }

    [Fact]
    public void ASingleValueIsAlreadySorted() => Assert.Empty(SortTrace.Sort(SortTrace.Algorithm.Bubble, [7]).Passes);

    [Fact]
    public void InputIsNotChanged()
    {
        int[] values = [3, 1, 2];

        SortTrace.Sort(SortTrace.Algorithm.Bubble, values);

        Assert.Equal([3, 1, 2], values);
    }

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentException>(() => SortTrace.Sort(SortTrace.Algorithm.Bubble, []));
        Assert.Throws<ArgumentException>(() => SortTrace.Sort(SortTrace.Algorithm.Bubble, new int[SortTrace.MostValues + 1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => SortTrace.Sort((SortTrace.Algorithm)99, [1, 2]));
    }
}
