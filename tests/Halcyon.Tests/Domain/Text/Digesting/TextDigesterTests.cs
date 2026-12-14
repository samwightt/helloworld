using Halcyon.Domain.Text.Digesting;

namespace Halcyon.Tests.Domain.Text.Digesting;

public class TextDigesterTests
{
    private const string Story = "Cats chase mice. Mice fear cats and cats love mice hunts. The sky was blue.";

    [Fact]
    public void Sentences_SplitAfterTerminalPunctuationAndCollapseWhitespace() =>
        Assert.Equal(["Hello there.", "How are you?", "Fine!"], TextDigester.Sentences("Hello   there.\nHow are you?  Fine!"));

    [Fact]
    public void Sentences_KeepAbbreviationsWithoutSpacesTogether() =>
        Assert.Equal(["Pi is 3.14 roughly."], TextDigester.Sentences("Pi is 3.14 roughly."));

    [Fact]
    public void Sentences_OfBlankTextAreNone() => Assert.Empty(TextDigester.Sentences("  \n "));

    [Fact]
    public void Digest_KeepsTheSentencesBuiltFromRecurringWords() =>
        Assert.Equal(["Cats chase mice."], TextDigester.Digest(Story, 1));

    [Fact]
    public void Digest_ReturnsKeptSentencesInOriginalOrder() =>
        Assert.Equal(["Cats chase mice.", "Mice fear cats and cats love mice hunts."], TextDigester.Digest(Story, 2));

    [Fact]
    public void Digest_WithMoreRequestedThanExistReturnsAll() => Assert.Equal(3, TextDigester.Digest(Story, 50).Count);

    [Fact]
    public void Digest_BreaksTiesTowardsEarlierSentences() =>
        Assert.Equal(["Alpha one.", "Beta two."], TextDigester.Digest("Alpha one. Beta two. Gamma three.", 2));

    [Fact]
    public void Digest_RejectsAnEmptySelection() => Assert.Throws<ArgumentOutOfRangeException>(() => TextDigester.Digest(Story, 0));

    [Fact]
    public void Digest_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => TextDigester.Digest(null!, 1));
}
