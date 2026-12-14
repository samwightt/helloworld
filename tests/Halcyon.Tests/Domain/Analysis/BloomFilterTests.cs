using Halcyon.Domain.Analysis;

namespace Halcyon.Tests.Domain.Analysis;

public class BloomFilterTests
{
    [Fact]
    public void AnEmptyFilterContainsNothing()
    {
        var filter = new BloomFilter(64, 3);
        Assert.False(filter.MightContain("anything"));
        Assert.Equal(0, filter.BitsSet);
    }

    [Fact]
    public void AddedWordsAreAlwaysFound()
    {
        var filter = new BloomFilter(512, 4);
        var words = Enumerable.Range(0, 100).Select(number => $"word{number}").ToList();
        words.ForEach(filter.Add);
        Assert.All(words, word => Assert.True(filter.MightContain(word)));
    }

    [Fact]
    public void AddingSetsAtMostHashesBits()
    {
        var filter = new BloomFilter(1000, 5);
        filter.Add("hello");
        Assert.InRange(filter.BitsSet, 1, 5);
    }

    [Fact]
    public void AddingTheSameWordTwiceChangesNothing()
    {
        var filter = new BloomFilter(64, 3);
        filter.Add("hello");
        var once = filter.BitsSet;
        filter.Add("hello");
        Assert.Equal(once, filter.BitsSet);
    }

    [Fact]
    public void TheObservedFalsePositiveRateIsNearTheEstimate()
    {
        var filter = new BloomFilter(2000, 4);
        foreach (var number in Enumerable.Range(0, 200))
        {
            filter.Add($"in{number}");
        }

        var wrong = Enumerable.Range(0, 5000).Count(number => filter.MightContain($"out{number}"));
        var estimate = BloomFilter.FalsePositiveRate(2000, 4, 200);
        Assert.InRange(wrong / 5000.0, estimate / 3, estimate * 3);
    }

    [Theory]
    [InlineData(100, 1, 0, 0.0)]
    [InlineData(1, 1, 1000, 1.0)]
    public void TheEstimateHasSensibleLimits(int bits, int hashes, int items, double expected) =>
        Assert.Equal(expected, BloomFilter.FalsePositiveRate(bits, hashes, items), 3);

    [Fact]
    public void MoreHashesCanLowerTheRateWhenTheFilterIsRoomy() =>
        Assert.True(BloomFilter.FalsePositiveRate(10_000, 7, 1000) < BloomFilter.FalsePositiveRate(10_000, 1, 1000));

    [Fact]
    public void RenderDrawsRowsOfTheRequestedWidth()
    {
        var filter = new BloomFilter(10, 1);
        filter.Add("a");
        var rows = filter.Render(4);
        Assert.Equal([4, 4, 2], rows.Select(row => row.Length));
        Assert.Equal(1, string.Concat(rows).Count(character => character == '#'));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(100_001, 1)]
    [InlineData(10, 0)]
    [InlineData(10, 33)]
    public void OutOfRangeSizesAreRefused(int bits, int hashes) => Assert.Throws<ArgumentOutOfRangeException>(() => new BloomFilter(bits, hashes));

    [Fact]
    public void ZeroWidthRowsAreRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new BloomFilter(8, 1).Render(0));
}
