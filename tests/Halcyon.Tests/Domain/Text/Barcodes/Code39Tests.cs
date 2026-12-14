using Halcyon.Domain.Text.Barcodes;

namespace Halcyon.Tests.Domain.Text.Barcodes;

public class Code39Tests
{
    [Fact]
    public void EveryCharacterHasNineElementsOfWhichThreeAreWide() =>
        Assert.All(Code39.Characters + "*", character =>
        {
            var pattern = Code39.PatternOf(character);
            Assert.Equal(9, pattern.Length);
            Assert.Equal(3, pattern.Count(element => element == '1'));
        });

    [Fact]
    public void NoTwoCharactersShareAPattern() =>
        Assert.Equal(Code39.Characters.Length + 1, (Code39.Characters + "*").Select(Code39.PatternOf).Distinct().Count());

    [Fact]
    public void TheStartMarkOpensTheBarcode()
    {
        var columns = Code39.Encode("A", 1);

        // '*' = bar, 3 spaces, bar, space, 3 bars, space, 3 bars, space, bar.
        Assert.Equal("#   # ### ###", string.Concat(columns.Take(13).Select(bar => bar ? '#' : ' ')));
        Assert.True(columns[0]);
        Assert.False(columns[1]);
        Assert.True(columns[^1]);
    }

    [Fact]
    public void ScalingMultipliesEveryColumn() =>
        Assert.Equal(Code39.Encode("AB", 1).Count * 3, Code39.Encode("AB", 3).Count);

    [Fact]
    public void LettersMayBeAnyCase() => Assert.Equal(Code39.Encode("ab", 1), Code39.Encode("AB", 1));

    [Fact]
    public void RenderRepeatsTheRowAndIndentsIt()
    {
        var lines = Code39.Render("1", 1, 3, '#');

        Assert.Equal(3, lines.Count);
        Assert.Single(lines.Distinct());
        Assert.StartsWith("  #   #", lines[0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a_b")]
    [InlineData("é")]
    public void UnsupportedTextIsRejected(string text) => Assert.Throws<ArgumentException>(() => Code39.Encode(text, 1));

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void BadSizesAreRejected(int scale, int height) => Assert.Throws<ArgumentOutOfRangeException>(() => Code39.Render("A", scale, height, '#'));
}
