using Halcyon.Domain.Text.Framing;

namespace Halcyon.Tests.Domain.Text.Framing;

public class TextFrameTests
{
    [Fact]
    public void ItBoxesTextWithPadding() =>
        Assert.Equal(["+------+", "| ab   |", "| cdef |", "+------+"], TextFrame.Draw("ab\ncdef\n", FrameStyle.Ascii, 1));

    [Fact]
    public void ZeroPaddingHugsTheText() =>
        Assert.Equal(["┌──┐", "│ab│", "└──┘"], TextFrame.Draw("ab", FrameStyle.Single, 0));

    [Fact]
    public void DoubleAndRoundUseTheirOwnCorners()
    {
        Assert.Equal(["╔═╗", "║a║", "╚═╝"], TextFrame.Draw("a", FrameStyle.Double, 0));
        Assert.Equal(["╭─╮", "│a│", "╰─╯"], TextFrame.Draw("a", FrameStyle.Round, 0));
    }

    [Fact]
    public void ATitleIsSetIntoTheTopEdge() =>
        Assert.Equal(["+- Hi -------+", "| a long one |", "+------------+"], TextFrame.Draw("a long one", FrameStyle.Ascii, 1, "Hi"));

    [Fact]
    public void ALongTitleWidensTheFrame()
    {
        var lines = TextFrame.Draw("a", FrameStyle.Ascii, 0, "Wide title");

        Assert.Equal("+- Wide title -+", lines[0]);
        Assert.Equal("|a             |", lines[1]);
        Assert.All(lines, line => Assert.Equal(lines[0].Length, line.Length));
    }

    [Fact]
    public void EmptyTextGivesAnEmptyBox() => Assert.Equal(["+--+", "|  |", "+--+"], TextFrame.Draw("", FrameStyle.Ascii, 1));

    [Fact]
    public void ANegativePaddingIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextFrame.Draw("a", FrameStyle.Ascii, -1));
}
