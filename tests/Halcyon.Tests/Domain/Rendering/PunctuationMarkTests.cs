using Halcyon.Domain.Text.Measuring;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class PunctuationMarkTests
{
    [Fact]
    public void ASeparatorAndATerminatorShareTheirTextAndToString()
    {
        Assert.Equal(", ", new Separator(", ").Text);
        Assert.Equal("!", new Terminator("!").ToString());
    }

    [Fact]
    public void MarksMayBeEmpty()
    {
        Assert.Equal(string.Empty, new Separator("").Text);
        Assert.Equal(string.Empty, new Terminator("").Text);
    }

    [Fact]
    public void ATabIsPrintableEnoughToRefuse() =>
        Assert.Throws<ArgumentException>(() => new Separator("\t"));

    [Theory]
    [InlineData("\u001b[31m", "U+001B (escape) at position 1")]
    [InlineData("ok\a", "U+0007 (bell) at position 3")]
    [InlineData("x\u0000", "U+0000 (null) at position 2")]
    [InlineData("\u007f", "U+007F (delete) at position 1")]
    [InlineData("a\u009bb", "U+009B at position 2")]
    public void ControlCharactersAreRefusedWithTheirCodeAndPosition(string text, string expected)
    {
        var separator = Assert.Throws<ArgumentException>(() => new Separator(text));
        var terminator = Assert.Throws<ArgumentException>(() => new Terminator(text));

        Assert.Contains(expected, separator.Message);
        Assert.Contains(expected, terminator.Message);
    }

    [Theory]
    [InlineData("\u202e", "U+202E (right-to-left override) at position 1")]
    [InlineData("a\u200bb", "U+200B (zero width space) at position 2")]
    [InlineData("!\ufeff", "U+FEFF (byte order mark) at position 2")]
    public void InvisibleFormattingCharactersAreRefused(string text, string expected) =>
        Assert.Contains(expected, Assert.Throws<ArgumentException>(() => new Terminator(text)).Message);

    [Fact]
    public void OrdinaryAndNonAsciiPunctuationIsAccepted()
    {
        Assert.Equal("、", new Separator("、").Text);
        Assert.Equal("¡!", new Terminator("¡!").Text);
        Assert.Equal(" ☺ ", new Separator(" ☺ ").Text);
    }

    [Fact]
    public void LineBreaksAreStillRefusedAsBefore() =>
        Assert.Contains("line feed", Assert.Throws<ArgumentException>(() => new Terminator("a\nb")).Message);

    [Fact]
    public void AMarkOfExactlyTheLongestLengthIsAccepted() =>
        Assert.Equal(PunctuationMark.LongestMark, new Separator(new string('-', PunctuationMark.LongestMark)).Text.Length);

    [Fact]
    public void AMarkOverTheLongestLengthIsRefusedAndSaysByHowMuch()
    {
        var failure = Assert.Throws<ArgumentException>(() => new Terminator(new string('-', PunctuationMark.LongestMark + 5)));

        Assert.Contains("5 too many", failure.Message);
    }

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => new Separator(null!));

    [Fact]
    public void ASeparatorIsNeverEqualToATerminatorWithTheSameText() =>
        Assert.False(((object)new Separator("!")).Equals(new Terminator("!")));

    [Fact]
    public void ToTokenPrintsTheMark()
    {
        var line = new System.Text.StringBuilder();

        new Separator(" - ").ToToken().AppendTo(line, LineParts.Of("a", "b"));

        Assert.Equal(" - ", line.ToString());
    }

    [Fact]
    public void FramedTemplatesPrintTheirMarksThroughTheTokens() =>
        Assert.Equal("a; b?", new Punctuation("; ", "?").Apply("a", "b"));

    [Fact]
    public void AMarkOfMaximalLengthInVisibleCharactersIsAcceptedWhateverItsCodeUnits() =>
        Assert.Equal(PunctuationMark.LongestMark, TextExtent.Measure(new Separator(string.Concat(Enumerable.Repeat("\U0001F600", PunctuationMark.LongestMark))).Text));
}
