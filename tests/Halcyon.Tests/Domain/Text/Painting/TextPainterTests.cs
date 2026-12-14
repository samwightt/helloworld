using Halcyon.Domain.Text.Painting;

namespace Halcyon.Tests.Domain.Text.Painting;

public class TextPainterTests
{
    private const string Esc = "\u001b";

    [Fact]
    public void EachCharacterGetsAColourAndAReset()
    {
        var painted = TextPainter.Paint("ab", PaintScheme.Rainbow, PaintUnit.Characters);

        Assert.Equal($"{Esc}[38;2;255;0;0ma{Esc}[0m{Esc}[38;2;255;0;255mb{Esc}[0m", painted);
    }

    [Fact]
    public void WhitespaceAndLineBreaksAreLeftAlone()
    {
        var painted = TextPainter.Paint("a b\n c", PaintScheme.Fire, PaintUnit.Characters);

        Assert.Equal("a b\n c", TextPainter.Strip(painted));
        Assert.DoesNotContain($"m {Esc}", painted.Replace($"{Esc}[0m ", "X"));
        Assert.Equal(3, painted.Split(Esc + "[38;2;").Length - 1);
    }

    [Fact]
    public void WordsShareAColour()
    {
        var painted = TextPainter.Paint("ab cd", PaintScheme.Rainbow, PaintUnit.Words);

        Assert.Equal(2, painted.Split(Esc + "[38;2;").Length - 1);
        Assert.Contains("mab" + Esc, painted);
    }

    [Fact]
    public void LinesShareAColour()
    {
        var painted = TextPainter.Paint("a b\nc d\n", PaintScheme.Ocean, PaintUnit.Lines);

        Assert.Equal(2, painted.Split(Esc + "[38;2;").Length - 1);
        Assert.EndsWith("\n", painted);
    }

    [Fact]
    public void ASingleUnitTakesTheFirstHue() =>
        Assert.StartsWith($"{Esc}[38;2;255;0;0m", TextPainter.Paint("x", PaintScheme.Rainbow, PaintUnit.Characters));

    [Theory]
    [InlineData("Rainbow")]
    [InlineData("Fire")]
    [InlineData("Ocean")]
    [InlineData("Forest")]
    public void EverySchemeColoursAndStripsBackToTheOriginal(string name)
    {
        var scheme = Enum.Parse<PaintScheme>(name);
        const string text = "The quick brown fox\njumps over\tthe lazy dog.";

        var painted = TextPainter.Paint(text, scheme, PaintUnit.Characters);

        Assert.NotEqual(text, painted);
        Assert.Equal(text, TextPainter.Strip(painted));
    }

    [Fact]
    public void AccentsStayWithTheirLetter() =>
        Assert.Equal(1, TextPainter.Paint("é", PaintScheme.Fire, PaintUnit.Characters).Split(Esc + "[38;2;").Length - 1);

    [Fact]
    public void TextWithNothingVisibleIsUnchanged()
    {
        Assert.Equal(" \n ", TextPainter.Paint(" \n ", PaintScheme.Rainbow, PaintUnit.Characters));
        Assert.Equal(string.Empty, TextPainter.Paint(string.Empty, PaintScheme.Rainbow, PaintUnit.Words));
    }

    [Fact]
    public void ColoursStayWithinByteRange()
    {
        var painted = TextPainter.Paint(new string('x', 500), PaintScheme.Rainbow, PaintUnit.Characters);

        foreach (var part in painted.Split(Esc + "[38;2;").Skip(1))
        {
            var channels = part[..part.IndexOf('m')].Split(';').Select(int.Parse).ToArray();
            Assert.All(channels, channel => Assert.InRange(channel, 0, 255));
        }
    }

    [Fact]
    public void StripRemovesOtherStyleCodesToo() => Assert.Equal("bold", TextPainter.Strip($"{Esc}[1mbold{Esc}[0m"));

    [Fact]
    public void NullIsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => TextPainter.Paint(null!, PaintScheme.Fire, PaintUnit.Words));
        Assert.Throws<ArgumentNullException>(() => TextPainter.Strip(null!));
    }
}
