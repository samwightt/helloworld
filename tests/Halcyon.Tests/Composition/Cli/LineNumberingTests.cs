using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class LineNumberingTests
{
    [Theory]
    [InlineData(LineNumbering.None, 1, "")]
    [InlineData(LineNumbering.Dot, 1, "1. ")]
    [InlineData(LineNumbering.Dot, 12, "12. ")]
    [InlineData(LineNumbering.Paren, 3, "3) ")]
    [InlineData(LineNumbering.Bracket, 7, "[7] ")]
    [InlineData(LineNumbering.Hash, 7, "#7 ")]
    [InlineData(LineNumbering.Colon, 12, "12: ")]
    [InlineData(LineNumbering.Dash, 4, "4 - ")]
    [InlineData(LineNumbering.Slash, 4, "4/ ")]
    [InlineData(LineNumbering.Arrow, 4, "4> ")]
    [InlineData(LineNumbering.Pipe, 4, "4| ")]
    [InlineData(LineNumbering.Star, 4, "4* ")]
    [InlineData(LineNumbering.Plus, 4, "4+ ")]
    [InlineData(LineNumbering.EqualsSign, 4, "4= ")]
    [InlineData(LineNumbering.Tilde, 4, "4~ ")]
    [InlineData(LineNumbering.Caret, 4, "4^ ")]
    [InlineData(LineNumbering.Percent, 4, "4% ")]
    [InlineData(LineNumbering.At, 4, "4@ ")]
    [InlineData(LineNumbering.Dollar, 4, "4$ ")]
    [InlineData(LineNumbering.Bang, 4, "4! ")]
    [InlineData(LineNumbering.Padded, 7, "07. ")]
    [InlineData(LineNumbering.Padded, 12, "12. ")]
    [InlineData(LineNumbering.Padded, 123, "123. ")]
    [InlineData(LineNumbering.Letter, 1, "a. ")]
    [InlineData(LineNumbering.Letter, 26, "z. ")]
    [InlineData(LineNumbering.Letter, 27, "aa. ")]
    [InlineData(LineNumbering.Letter, 52, "az. ")]
    [InlineData(LineNumbering.Letter, 53, "ba. ")]
    [InlineData(LineNumbering.Letter, 702, "zz. ")]
    [InlineData(LineNumbering.Letter, 703, "aaa. ")]
    [InlineData(LineNumbering.UpperRoman, 14, "XIV. ")]
    [InlineData(LineNumbering.UpperLetter, 27, "AA. ")]
    [InlineData(LineNumbering.Roman, 1, "i. ")]
    [InlineData(LineNumbering.Roman, 4, "iv. ")]
    [InlineData(LineNumbering.Roman, 9, "ix. ")]
    [InlineData(LineNumbering.Roman, 14, "xiv. ")]
    [InlineData(LineNumbering.Roman, 49, "xlix. ")]
    [InlineData(LineNumbering.Roman, 1994, "mcmxciv. ")]
    public void Prefix_WordsTheNumber(LineNumbering numbering, int number, string expected) =>
        Assert.Equal(expected, numbering.Prefix(number));

    [Fact]
    public void Prefix_RefusesANumberBelowOne() =>
        Assert.Equal("number", Assert.Throws<ArgumentOutOfRangeException>(() => LineNumbering.Dot.Prefix(0)).ParamName);

    [Fact]
    public void Prefix_RefusesAnUnknownNumbering() =>
        Assert.Equal("numbering", Assert.Throws<ArgumentOutOfRangeException>(() => ((LineNumbering)99).Prefix(1)).ParamName);

    [Theory]
    [InlineData(LineNumbering.Dot, 7, 3, "007. ")]
    [InlineData(LineNumbering.Bracket, 7, 2, "[07] ")]
    [InlineData(LineNumbering.Hash, 12, 4, "#0012 ")]
    [InlineData(LineNumbering.Padded, 7, 4, "0007. ")]
    [InlineData(LineNumbering.Padded, 7, 1, "07. ")]
    [InlineData(LineNumbering.Roman, 4, 5, "iv. ")]
    [InlineData(LineNumbering.Letter, 3, 5, "c. ")]
    [InlineData(LineNumbering.Dot, 1234, 2, "1234. ")]
    public void Prefix_WithAWidth_PadsDigitsWithZeros(LineNumbering numbering, int number, int width, string expected) =>
        Assert.Equal(expected, numbering.Prefix(number, width));

    [Fact]
    public void Prefix_WithAWidthBelowOne_Throws() =>
        Assert.Equal("width", Assert.Throws<ArgumentOutOfRangeException>(() => LineNumbering.Dot.Prefix(1, 0)).ParamName);

    [Fact]
    public void EveryNumbering_EndsWithASpaceAndNoneAddsNothing()
    {
        foreach (var numbering in Enum.GetValues<LineNumbering>())
        {
            var prefix = numbering.Prefix(7);
            Assert.Equal(numbering == LineNumbering.None, prefix.Length == 0);
            Assert.True(prefix.Length == 0 || prefix.EndsWith(' '));
        }
    }
}
