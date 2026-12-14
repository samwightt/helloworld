using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class BlockLettersTests
{
    [Fact]
    public void AnI_IsDrawnFiveRowsTall() =>
        Assert.Equal("#####\n  #\n  #\n  #\n#####", BlockLetters.Draw("i", '#', 1, 0));

    [Fact]
    public void Letters_AreSeparatedByTheSpacing()
    {
        var one = BlockLetters.Draw("ii", '#', 1, 0).Split('\n')[0];
        var three = BlockLetters.Draw("ii", '#', 3, 0).Split('\n')[0];

        Assert.Equal("##### #####", one);
        Assert.Equal("#####   #####", three);
        Assert.Equal("##########", BlockLetters.Draw("ii", '#', 0, 0).Split('\n')[0]);
    }

    [Fact]
    public void TheFill_ReplacesTheBlockCharacter() =>
        Assert.Equal("*****\n  *\n  *\n  *\n*****", BlockLetters.Draw("I", '*', 1, 0));

    [Fact]
    public void TheCase_DoesNotMatter() =>
        Assert.Equal(BlockLetters.Draw("Hello", '#', 1, 0), BlockLetters.Draw("hELLO", '#', 1, 0));

    [Fact]
    public void ASpace_DrawsAsAGap()
    {
        var firstRow = BlockLetters.Draw("i i", '#', 1, 0).Split('\n')[0];

        Assert.Equal("#####    #####", firstRow);
    }

    [Fact]
    public void NoRow_HasTrailingSpaces() =>
        Assert.All(BlockLetters.Draw("jam. 42?", '#', 2, 0).Split('\n'), row => Assert.Equal(row.TrimEnd(), row));

    [Fact]
    public void EveryCharacterOfTheFont_DrawsFiveRowsOfEqualWidth()
    {
        foreach (var c in BlockLetters.Characters)
        {
            var rows = BlockLetters.Draw(c.ToString(), '#', 1, 0).Split('\n');

            Assert.Equal(BlockLetters.Height, rows.Length);
            Assert.Contains(rows, row => row.Contains('#'));
            Assert.All(rows, row => Assert.True(row.Length <= 5, $"{c}: '{row}'"));
        }
    }

    [Fact]
    public void TheFont_HasLettersDigitsAndMarks() =>
        Assert.Equal("!-.0123456789?ABCDEFGHIJKLMNOPQRSTUVWXYZ", BlockLetters.Characters);

    [Fact]
    public void WithAMaxWidth_WordsMoveToANewRowSeparatedByABlankLine()
    {
        var drawing = BlockLetters.Draw("ab cd", '#', 0, 12);

        Assert.Equal(2, drawing.Split("\n\n").Length);
        Assert.All(drawing.Replace("\n\n", "\n").Split('\n'), row => Assert.True(row.Length <= 12));
    }

    [Fact]
    public void WithAMaxWidth_WordsThatFitStayTogether() =>
        Assert.Single(BlockLetters.Draw("a b", '#', 1, 40).Split("\n\n"));

    [Fact]
    public void AWordWiderThanTheMaxWidth_IsNotSplit()
    {
        var rows = BlockLetters.Draw("abc", '#', 1, 5).Split('\n');

        Assert.Equal(5, rows.Length);
        Assert.True(rows[0].Length > 5);
    }

    [Fact]
    public void EmptyText_DrawsNothing() =>
        Assert.Equal("", BlockLetters.Draw("   ", '#', 1, 0));

    [Fact]
    public void ACharacterTheFontLacks_IsRefused() =>
        Assert.Contains("Cannot draw '@'", Assert.Throws<ArgumentException>(() => BlockLetters.Draw("a@b", '#', 1, 0)).Message);

    [Fact]
    public void BadSettings_AreRefused()
    {
        Assert.Equal("spacing", Assert.Throws<ArgumentOutOfRangeException>(() => BlockLetters.Draw("a", '#', -1, 0)).ParamName);
        Assert.Equal("spacing", Assert.Throws<ArgumentOutOfRangeException>(() => BlockLetters.Draw("a", '#', BlockLetters.MostSpacing + 1, 0)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => BlockLetters.Draw("a", '#', 1, -1)).ParamName);
        Assert.Equal("fill", Assert.Throws<ArgumentException>(() => BlockLetters.Draw("a", ' ', 1, 0)).ParamName);
        Assert.Throws<ArgumentNullException>(() => BlockLetters.Draw(null!, '#', 1, 0));
    }
}
