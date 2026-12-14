using Halcyon.Domain.Tables;

namespace Halcyon.Tests.Domain.Tables;

public class DelimitedTextTests
{
    private static string Flat(string text, char delimiter = ',') =>
        string.Join("/", DelimitedText.Parse(text, delimiter).Select(row => string.Join("|", row)));

    [Fact]
    public void ItSplitsRowsAndFields() => Assert.Equal("a|b/c|d", Flat("a,b\nc,d\n"));

    [Fact]
    public void ItAcceptsWindowsLineEndingsAndSkipsBlankLines() => Assert.Equal("a|b/c|d", Flat("a,b\r\n\r\nc,d\r\n"));

    [Fact]
    public void ItKeepsEmptyFields() => Assert.Equal("a||c/|", Flat("a,,c\n,\n"));

    [Fact]
    public void ItReadsQuotedFields()
    {
        var rows = DelimitedText.Parse("\"x,y\",\"say \"\"hi\"\"\",\"two\nlines\"\n", ',');

        Assert.Equal(["x,y", "say \"hi\"", "two\nlines"], rows[0]);
    }

    [Fact]
    public void ItHonoursTheDelimiter() => Assert.Equal("a,b|c", Flat("a,b\tc", '\t'));

    [Fact]
    public void RowsMayDifferInLength() => Assert.Equal("a/b|c|d", Flat("a\nb,c,d"));

    [Fact]
    public void EmptyTextHasNoRows() => Assert.Empty(DelimitedText.Parse("", ','));

    [Fact]
    public void AnUnclosedQuoteIsRefused() =>
        Assert.Equal("The quoted field on line 2 is never closed.", Assert.Throws<FormatException>(() => DelimitedText.Parse("a\n\"b", ',')).Message);

    [Fact]
    public void TextAfterAClosingQuoteIsRefused() =>
        Assert.Contains("Unexpected 'x' after a closing quote on line 1.", Assert.Throws<FormatException>(() => DelimitedText.Parse("\"a\"x", ',')).Message);

    [Theory]
    [InlineData('"')]
    [InlineData('\n')]
    [InlineData('\r')]
    public void BadDelimitersAreRefused(char delimiter) => Assert.Throws<ArgumentException>(() => DelimitedText.Parse("a", delimiter));

    [Fact]
    public void NullTextIsRefused() => Assert.Throws<ArgumentNullException>(() => DelimitedText.Parse(null!, ','));
}
