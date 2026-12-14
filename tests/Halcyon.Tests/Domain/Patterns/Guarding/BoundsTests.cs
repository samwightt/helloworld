using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Tests.Domain.Patterns.Guarding;

public class BoundsTests
{
    [Fact]
    public void Positive_ReturnsAValueAboveZero() => Assert.Equal(3, Bounds.Positive(3, "A thing"));

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public void Positive_SaysWhatTheNumberWasForAndWhatItWas(int value)
    {
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => Bounds.Positive(value, "A memo's capacity"));
        Assert.Equal("value", failure.ParamName);
        Assert.Equal(value, failure.ActualValue);
        Assert.Contains($"A memo's capacity must be positive, but was {value}.", failure.Message);
    }

    [Fact]
    public void NotNegative_AllowsZeroAndRefusesBelow()
    {
        Assert.Equal(0L, Bounds.NotNegative(0L, "A count"));
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => Bounds.NotNegative(-1L, "A count"));
        Assert.Contains("A count must not be negative, but was -1.", failure.Message);
    }

    [Fact]
    public void AtLeast_AllowsTheMinimumAndNamesItWhenMissed()
    {
        Assert.Equal(1L, Bounds.AtLeast(1L, 1L, "A sequence"));
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => Bounds.AtLeast(0L, 1L, "A sequence"));
        Assert.Contains("A sequence must be at least 1, but was 0.", failure.Message);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(2, 3)]
    public void Within_ReturnsAPositionInsideTheCollection(int index, int count) => Assert.Equal(index, Bounds.Within(index, count, "A table"));

    [Theory]
    [InlineData(-1, 3, "positions run from 0 to 2")]
    [InlineData(3, 3, "positions run from 0 to 2")]
    [InlineData(0, 0, "it is empty")]
    public void Within_SaysWhichPositionsExist(int index, int count, string range)
    {
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => Bounds.Within(index, count, "A table"));
        Assert.Equal("index", failure.ParamName);
        Assert.Contains($"A table has no position {index}: {range}.", failure.Message);
    }

    [Fact]
    public void Positive_AcceptsAnySpanLongerThanNone() => Assert.Equal(TimeSpan.FromMilliseconds(1), Bounds.Positive(TimeSpan.FromMilliseconds(1), "A wait"));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Positive_NamesTheSpanThatWasNotLongerThanNone(int seconds)
    {
        var span = TimeSpan.FromSeconds(seconds);
        var failure = Assert.Throws<ArgumentOutOfRangeException>(() => Bounds.Positive(span, "A gate's patience"));
        Assert.Equal("span", failure.ParamName);
        Assert.Equal(span, failure.ActualValue);
        Assert.Contains($"A gate's patience must be longer than no time, but was {span}.", failure.Message);
    }
}
