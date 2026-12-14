using Halcyon.Domain.Text.Symmetry;

namespace Halcyon.Tests.Domain.Text.Symmetry;

public class PalindromeFinderTests
{
    [Fact]
    public void ItIgnoresCaseSpacingAndPunctuation()
    {
        var found = PalindromeFinder.Find("Well. A man, a plan, a canal: Panama! Yes.", 10, 5);

        var only = Assert.Single(found);
        Assert.Equal("A man, a plan, a canal: Panama", only.Text);
        Assert.Equal(21, only.Letters);
        Assert.Equal(6, only.Index);
    }

    [Fact]
    public void EvenLengthPalindromesAreFound() => Assert.Equal("abba", PalindromeFinder.Find("xabbay", 4, 1)[0].Text);

    [Fact]
    public void ResultsAreLongestFirstThenEarliest() =>
        Assert.Equal(["racecar", "level", "abcba"], PalindromeFinder.Find("level abcba racecar", 5, 3).Select(p => p.Text));

    [Fact]
    public void TheSameLettersAreReportedOnce() =>
        Assert.Single(PalindromeFinder.Find("level Level LEVEL", 5, 10), p => p.Letters == 5);

    [Fact]
    public void ShortPassagesAreLeftOut() => Assert.Empty(PalindromeFinder.Find("abc def", 2, 5));

    [Fact]
    public void TopLimitsTheResults() => Assert.Single(PalindromeFinder.Find("aa bb cc", 2, 1));

    [Fact]
    public void DigitsCount() => Assert.Equal("12321", PalindromeFinder.Find("x 12321 y", 5, 1)[0].Text);

    [Fact]
    public void EmptyTextHasNone() => Assert.Empty(PalindromeFinder.Find("", 1, 1));

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void BadLimitsAreRejected(int minimum, int top) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PalindromeFinder.Find("abc", minimum, top));
}
