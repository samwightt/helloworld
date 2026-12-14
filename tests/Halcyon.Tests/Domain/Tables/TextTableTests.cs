using Halcyon.Domain.Tables;

namespace Halcyon.Tests.Domain.Tables;

public class TextTableTests
{
    private static readonly IReadOnlyList<IReadOnlyList<string>> Rows = [["name", "qty"], ["apple", "3"], ["fig"]];

    [Fact]
    public void Plain_AlignsColumnsAndRulesTheHeader() =>
        Assert.Equal("name   qty\n-----  ---\napple  3\nfig", TextTable.Render(Rows, TableStyle.Plain, true, CellAlignment.Left));

    [Fact]
    public void Plain_WithoutAHeaderHasNoRule() =>
        Assert.Equal("name   qty\napple  3\nfig", TextTable.Render(Rows, TableStyle.Plain, false, CellAlignment.Left));

    [Fact]
    public void Plain_RightAlignsAndCenters()
    {
        Assert.Equal(" name  qty\n-----  ---\napple    3\n  fig", TextTable.Render(Rows, TableStyle.Plain, true, CellAlignment.Right));
        Assert.Equal("name   qty\n-----  ---\napple   3\n fig", TextTable.Render(Rows, TableStyle.Plain, true, CellAlignment.Center));
    }

    [Fact]
    public void Markdown_RendersARuleRowWithAlignmentMarkers()
    {
        Assert.Equal("| name  | qty |\n| ----- | --- |\n| apple | 3   |\n| fig   |     |", TextTable.Render(Rows, TableStyle.Markdown, true, CellAlignment.Left));
        Assert.Contains("| ----: | --: |", TextTable.Render(Rows, TableStyle.Markdown, true, CellAlignment.Right));
        Assert.Contains("| :---: | :-: |", TextTable.Render(Rows, TableStyle.Markdown, true, CellAlignment.Center));
    }

    [Fact]
    public void Markdown_EscapesPipes() =>
        Assert.Contains("a\\|b", TextTable.Render([["h"], ["a|b"]], TableStyle.Markdown, true, CellAlignment.Left));

    [Fact]
    public void Box_DrawsBorders() =>
        Assert.Equal(
            "+-------+-----+\n| name  | qty |\n+-------+-----+\n| apple | 3   |\n| fig   |     |\n+-------+-----+",
            TextTable.Render(Rows, TableStyle.Box, true, CellAlignment.Left));

    [Fact]
    public void Box_WithoutAHeaderHasOnlyOuterBorders() =>
        Assert.Equal(
            "+---+\n| a |\n| b |\n+---+",
            TextTable.Render([["a"], ["b"]], TableStyle.Box, false, CellAlignment.Left));

    [Fact]
    public void Box_WithOnlyAHeaderDoesNotDoubleTheBorder() =>
        Assert.Equal("+---+\n| a |\n+---+", TextTable.Render([["a"]], TableStyle.Box, true, CellAlignment.Left));

    [Fact]
    public void NewlinesInCellsBecomeSpaces() =>
        Assert.Equal("a b", TextTable.Render([["a\nb"]], TableStyle.Plain, false, CellAlignment.Left));

    [Theory]
    [InlineData("Plain")]
    [InlineData("Markdown")]
    [InlineData("Box")]
    public void NoRowsRenderNothing(string style) =>
        Assert.Equal("", TextTable.Render([], Enum.Parse<TableStyle>(style), true, CellAlignment.Left));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => TextTable.Render(null!, TableStyle.Plain, true, CellAlignment.Left));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextTable.Render(Rows, (TableStyle)99, true, CellAlignment.Left));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextTable.Render(Rows, TableStyle.Plain, true, (CellAlignment)99));
    }
}
