using Halcyon.Domain.Text.Wrapping;

namespace Halcyon.Tests.Domain.Text.Wrapping;

public class TextWrapperTests
{
    private const string Text = "the quick brown fox jumps over the lazy dog";

    [Fact]
    public void ItPacksWordsGreedilyWithinTheWidth() =>
        Assert.Equal(["the quick brown", "fox jumps over", "the lazy dog"], TextWrapper.Wrap(Text, 15, TextAlignment.Left));

    [Fact]
    public void NoLineExceedsTheWidth() =>
        Assert.All(TextWrapper.Wrap(Text, 10, TextAlignment.Left), line => Assert.True(line.Length <= 10));

    [Fact]
    public void ALongWordKeepsALineToItself() =>
        Assert.Equal(["a", "extraordinary", "b"], TextWrapper.Wrap("a extraordinary b", 5, TextAlignment.Left));

    [Fact]
    public void LineBreaksInsideAParagraphAreJoined() =>
        Assert.Equal(["one two three"], TextWrapper.Wrap("one\ntwo\r\nthree", 20, TextAlignment.Left));

    [Fact]
    public void BlankLinesSeparateParagraphs() =>
        Assert.Equal(["one two", string.Empty, "three"], TextWrapper.Wrap("one two\n\n\n  \nthree\n", 20, TextAlignment.Left));

    [Fact]
    public void TextWithoutWordsGivesNoLines() => Assert.Empty(TextWrapper.Wrap(" \n\n ", 10, TextAlignment.Left));

    [Fact]
    public void ItAlignsToTheRight() => Assert.Equal(["    ab", " abcde"], TextWrapper.Wrap("ab abcde", 6, TextAlignment.Right));

    [Fact]
    public void ItCentresLines() => Assert.Equal([" ab", "abcd"], TextWrapper.Wrap("ab abcd", 5, TextAlignment.Center));

    [Fact]
    public void ItJustifiesAllButTheLastLine()
    {
        var lines = TextWrapper.Wrap(Text, 20, TextAlignment.Justify);

        Assert.All(lines.Take(lines.Count - 1), line => Assert.Equal(20, line.Length));
        Assert.Equal("dog", lines[^1]);
    }

    [Fact]
    public void JustifyingSpreadsExtraSpacesToTheLeftGaps() =>
        Assert.Equal(["a  b  c", "dd"], TextWrapper.Wrap("a b c dd", 7, TextAlignment.Justify));

    [Fact]
    public void AWidthBelowOneIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextWrapper.Wrap("x", 0, TextAlignment.Left));

    // The plain-text overload (used by lorem, markov, columns and Lua).
    [Fact]
    public void Wrap_BreaksAtSpacesWithinTheWidth() =>
        Assert.Equal("the quick\nbrown fox\njumps over", TextWrapper.Wrap("the quick brown fox jumps over", 11));

    [Fact]
    public void Wrap_NeverExceedsTheWidthExceptForALongWord()
    {
        var lines = TextWrapper.Wrap("a extraordinarily b cc", 8).Split('\n');

        Assert.Equal(["a", "extraordinarily", "b cc"], lines);
    }

    [Fact]
    public void Wrap_KeepsParagraphsApart() =>
        Assert.Equal("aaa bbb\n\nccc ddd", TextWrapper.Wrap("aaa bbb\n\nccc ddd", 20));

    [Fact]
    public void Wrap_TreatsLineBreaksInsideAParagraphAsSpaces() =>
        Assert.Equal("aaa bbb ccc", TextWrapper.Wrap("aaa\nbbb  ccc", 20));

    [Fact]
    public void Wrap_AcceptsWindowsLineEndings() =>
        Assert.Equal("aaa\n\nbbb", TextWrapper.Wrap("aaa\r\n\r\nbbb", 20));

    [Fact]
    public void Wrap_OfEmptyText_IsEmpty() =>
        Assert.Equal("", TextWrapper.Wrap("", 20));

    [Theory]
    [InlineData(TextWrapper.LeastWidth - 1)]
    [InlineData(TextWrapper.MostWidth + 1)]
    public void Wrap_RejectsAWidthOutsideTheRange(int width) =>
        Assert.Equal("width", Assert.Throws<ArgumentOutOfRangeException>(() => TextWrapper.Wrap("x", width)).ParamName);

    [Fact]
    public void Wrap_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => TextWrapper.Wrap(null!, 20));
}
