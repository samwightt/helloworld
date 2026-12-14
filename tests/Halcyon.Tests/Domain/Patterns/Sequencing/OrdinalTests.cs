using Halcyon.Domain.Patterns.Sequencing;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

public class OrdinalTests
{
    [Fact]
    public void Of_CountsFromOne() =>
        Assert.Equal("layer 2 of 5", new Ordinal(1, 5).Of("layer"));

    [Fact]
    public void Starting_CapitalizesTheFirstLetter() =>
        Assert.Equal("Rule 3 of 3", new Ordinal(2, 3).Starting("rule"));

    [Fact]
    public void Numbered_TakesAOneBasedNumber() =>
        Assert.Equal(new Ordinal(0, 4), Ordinal.Numbered(1, 4));

    [Theory]
    [InlineData(0, 3, true, false)]
    [InlineData(1, 3, false, false)]
    [InlineData(2, 3, false, true)]
    [InlineData(0, 1, false, false)]
    public void IsFirstAndIsLast_AreTrueOnlyAtTheEndsOfAtLeastTwo(int index, int count, bool first, bool last)
    {
        var place = new Ordinal(index, count);
        Assert.Equal(first, place.IsFirst);
        Assert.Equal(last, place.IsLast);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(-1, 2)]
    public void Constructor_RefusesAnIndexOutsideTheSequence(int index, int count) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ordinal(index, count));

    [Fact]
    public void Numbered_RefusesZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Ordinal.Numbered(0, 3));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Of_RefusesABlankNoun(string noun) =>
        Assert.Throws<ArgumentException>(() => new Ordinal(0, 2).Of(noun));
}
