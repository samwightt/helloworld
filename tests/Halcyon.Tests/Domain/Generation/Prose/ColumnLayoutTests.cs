using Halcyon.Domain.Text.Wrapping;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class ColumnLayoutTests
{
    private const string Text = "aaa bbb ccc ddd eee fff";

    [Fact]
    public void ItFillsColumnsTopToBottomThenLeftToRight() =>
        Assert.Equal("aaa bbb    eee fff\nccc ddd", ColumnLayout.Render(Text, 2, 8, 4, null));

    [Fact]
    public void ADividerSitsInTheMiddleOfTheGap()
    {
        var lines = ColumnLayout.Render(Text, 2, 8, 5, '|').Split('\n');

        Assert.Equal("aaa bbb  |  eee fff", lines[0]);
        Assert.Equal("ccc ddd  |", lines[1]);
    }

    [Fact]
    public void ColumnsAreAlignedAndNoLineEndsInASpace()
    {
        var lines = ColumnLayout.Render("one two three four five six seven eight nine ten", 3, 10, 3, null).Split('\n');

        Assert.All(lines, line => Assert.Equal(line.TrimEnd(), line));
        Assert.True(lines.Length >= 2);
    }

    [Fact]
    public void OneColumnJustWraps() => Assert.Equal(TextWrapper.Wrap(Text, 8), ColumnLayout.Render(Text, 1, 8, 1, null));

    [Fact]
    public void AColumnWithALongWordStretchesOnlyItself()
    {
        var lines = ColumnLayout.Render("tiny supercalifragilistic tiny tiny", 2, 8, 2, null).Split('\n');

        Assert.Equal("tiny" + new string(' ', 18) + "tiny", lines[0]);
        Assert.Equal("supercalifragilistic  tiny", lines[1]);
    }

    [Fact]
    public void ParagraphBreaksStayInTheColumns() =>
        Assert.Equal("aaa\n     ccc ddd\nbbb", ColumnLayout.Render("aaa\n\nbbb\n\nccc ddd", 2, 8, 2, null));

    [Fact]
    public void FewLinesMayLeaveSomeColumnsEmpty() => Assert.Equal("one two", ColumnLayout.Render("one\ntwo", 5, 8, 2, null));

    [Theory]
    [InlineData("")]
    [InlineData("   \n ")]
    public void NothingToSetGivesNothing(string text) => Assert.Equal("", ColumnLayout.Render(text, 2, 20, 2, null));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => ColumnLayout.Render(null!, 2, 20, 2, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ColumnLayout.Render(Text, 0, 20, 2, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ColumnLayout.Render(Text, 13, 20, 2, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ColumnLayout.Render(Text, 2, 7, 2, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ColumnLayout.Render(Text, 2, 20, 0, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ColumnLayout.Render(Text, 2, 20, 21, null));
        Assert.Throws<ArgumentException>(() => ColumnLayout.Render(Text, 2, 20, 2, ' '));
        Assert.Throws<ArgumentException>(() => ColumnLayout.Render(Text, 2, 20, 2, '\t'));
    }
}
