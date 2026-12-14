using Halcyon.Domain.Text.Spirals;

namespace Halcyon.Tests.Domain.Text.Spirals;

public class TextSpiralTests
{
    private const string Digits = "123456789";

    [Fact]
    public void ItWindsClockwise() => Assert.Equal(["123", "894", "765"], TextSpiral.Wind(Digits, true, '.'));

    [Fact]
    public void ItWindsAnticlockwise() => Assert.Equal(["187", "296", "345"], TextSpiral.Wind(Digits, false, '.'));

    [Fact]
    public void ASingleCharacterIsAOneCellGrid() => Assert.Equal(["x"], TextSpiral.Wind("x", true, '.'));

    [Fact]
    public void LeftoverCellsTakeTheFill() => Assert.Equal(["abc", "..d", ".fe"], TextSpiral.Wind("abcdef", true, '.'));

    [Fact]
    public void WhitespaceIsSkipped() => Assert.Equal(["ab", "dc"], TextSpiral.Wind("a b\nc\td", true, '.'));

    [Fact]
    public void AccentedLettersStayWhole() => Assert.Equal(["e\u0301a", "ba"], TextSpiral.Wind("e\u0301aab", true, '.'));

    [Fact]
    public void EveryCharacterAppearsExactlyOnce()
    {
        const string text = "the quick brown fox jumps";
        var rows = TextSpiral.Wind(text, true, '#');
        var letters = string.Concat(rows).Where(character => character != '#').Order();

        Assert.Equal(text.Where(character => character != ' ').Order(), letters);
        Assert.All(rows, row => Assert.Equal(rows.Count, row.Length));
    }

    [Fact]
    public void TextWithoutCharactersGivesNoRows() => Assert.Empty(TextSpiral.Wind(" \n ", true, '.'));
}
