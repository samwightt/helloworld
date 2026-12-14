using Halcyon.Domain.Lines;

namespace Halcyon.Tests.Domain.Lines;

public class LineSplitterTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("a", "a")]
    [InlineData("a\nb\n", "a/b")]
    [InlineData("a\r\nb\r\n", "a/b")]
    [InlineData("a\n\nb", "a//b")]
    public void ItSplitsLines(string text, string expected) => Assert.Equal(expected, string.Join("/", LineSplitter.Split(text)));

    [Fact]
    public void NullIsRefused() => Assert.Throws<ArgumentNullException>(() => LineSplitter.Split(null!));
}
