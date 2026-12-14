using Halcyon.Domain.Generation;

namespace Halcyon.Tests.Domain.Generation;

public class TextWrapperTests
{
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
