using Halcyon.Domain.Text.Concordance;

namespace Halcyon.Tests.Domain.Text.Concordance;

public class KeywordInContextTests
{
    private const string Text = "The cat sat on the mat.\nA cat is a cat; the Cat purrs. Concatenate!";

    [Fact]
    public void KeywordsLineUpInAColumn()
    {
        var lines = KeywordInContext.Find(Text, "cat", 15, ignoreCase: false);

        Assert.Equal(3, lines.Count);
        Assert.All(lines, line => Assert.Equal("cat", line.Substring(15, 3)));
        Assert.Equal("           The cat sat on the mat", lines[0]);
    }

    [Fact]
    public void LineBreaksCountAsSpaces() =>
        Assert.Equal(" on the mat. A cat is a cat; the", KeywordInContext.Find(Text, "cat", 15, false)[1]);

    [Fact]
    public void ItMatchesWholeWordsOnly() =>
        Assert.All(KeywordInContext.Find(Text, "cat", 5, true), line => Assert.DoesNotContain("Concat", line.Substring(0, 5) + line.Substring(5, 3)));

    [Fact]
    public void IgnoreCaseFindsEveryCase()
    {
        Assert.Equal(3, KeywordInContext.Find(Text, "cat", 5, false).Count);
        Assert.Equal(4, KeywordInContext.Find(Text, "cat", 5, true).Count);
    }

    [Fact]
    public void AMissingWordFindsNothing() => Assert.Empty(KeywordInContext.Find(Text, "dog", 10, true));

    [Fact]
    public void ZeroWidthShowsTheKeywordsAlone() => Assert.Equal(["cat", "cat", "cat"], KeywordInContext.Find(Text, "cat", 0, false));

    [Theory]
    [InlineData("")]
    [InlineData("two words")]
    public void BadWordsAreRejected(string word) => Assert.Throws<ArgumentException>(() => KeywordInContext.Find(Text, word, 5, false));

    [Fact]
    public void ANegativeWidthIsRejected() => Assert.Throws<ArgumentOutOfRangeException>(() => KeywordInContext.Find(Text, "cat", -1, false));
}
