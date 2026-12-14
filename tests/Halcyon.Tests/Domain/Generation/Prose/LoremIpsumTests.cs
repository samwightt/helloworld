using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class LoremIpsumTests
{
    [Fact]
    public void Words_GivesTheRequestedCountOfLowerCaseWords()
    {
        var words = LoremIpsum.Words(25, 1).Split(' ');

        Assert.Equal(25, words.Length);
        Assert.All(words, word => Assert.Matches("^[a-z]+$", word));
    }

    [Fact]
    public void Words_AreReproducibleForASeedAndDifferForAnother()
    {
        Assert.Equal(LoremIpsum.Words(20, 7), LoremIpsum.Words(20, 7));
        Assert.NotEqual(LoremIpsum.Words(20, 7), LoremIpsum.Words(20, 8));
    }

    [Fact]
    public void Sentences_AreCapitalisedEndWithAFullStopAndRunFiveToTwelveWords()
    {
        var text = LoremIpsum.Sentences(40, 3);
        var sentences = text.Split(". ", StringSplitOptions.None);

        Assert.Equal(40, sentences.Length);
        Assert.EndsWith(".", text);
        foreach (var sentence in sentences)
        {
            var words = sentence.TrimEnd('.').Split(' ');
            Assert.InRange(words.Length, 5, 12);
            Assert.True(char.IsUpper(words[0][0]));
        }
    }

    [Fact]
    public void Paragraphs_AreSeparatedByABlankLineAndHoldThreeToSixSentences()
    {
        var paragraphs = LoremIpsum.Paragraphs(10, 5).Split("\n\n");

        Assert.Equal(10, paragraphs.Length);
        Assert.All(paragraphs, paragraph => Assert.InRange(paragraph.Split(". ").Length, 3, 6));
        Assert.Equal(LoremIpsum.Paragraphs(10, 5), string.Join("\n\n", paragraphs));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(LoremIpsum.MostUnits + 1)]
    public void EveryGenerator_RejectsACountOutsideTheRange(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LoremIpsum.Words(count, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LoremIpsum.Sentences(count, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LoremIpsum.Paragraphs(count, 1));
    }

    [Fact]
    public void TheLimits_AreAccepted()
    {
        Assert.NotEmpty(LoremIpsum.Words(1, 0));
        Assert.NotEmpty(LoremIpsum.Words(LoremIpsum.MostUnits, 0));
    }
}
