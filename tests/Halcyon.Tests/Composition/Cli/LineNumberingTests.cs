using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class LineNumberingTests
{
    [Theory]
    [InlineData(LineNumbering.None, 1, "")]
    [InlineData(LineNumbering.Dot, 1, "1. ")]
    [InlineData(LineNumbering.Dot, 12, "12. ")]
    [InlineData(LineNumbering.Paren, 3, "3) ")]
    public void Prefix_WordsTheNumber(LineNumbering numbering, int number, string expected) =>
        Assert.Equal(expected, numbering.Prefix(number));

    [Fact]
    public void Prefix_RefusesANumberBelowOne() =>
        Assert.Equal("number", Assert.Throws<ArgumentOutOfRangeException>(() => LineNumbering.Dot.Prefix(0)).ParamName);

    [Fact]
    public void Prefix_RefusesAnUnknownNumbering() =>
        Assert.Equal("numbering", Assert.Throws<ArgumentOutOfRangeException>(() => ((LineNumbering)99).Prefix(1)).ParamName);
}
