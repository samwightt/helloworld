using Halcyon.Domain.Trees;

namespace Halcyon.Tests.Domain.Trees;

public class OutlineTreeTests
{
    [Fact]
    public void ItDrawsAnOutlineWithBranches() =>
        Assert.Equal(
            "root\n├── a\n│   └── b\n└── c\nsecond",
            OutlineTree.FromOutline("root\n  a\n    b\n  c\nsecond\n").Render(false));

    [Fact]
    public void ItCanDrawWithAscii() =>
        Assert.Equal("root\n|-- a\n|   `-- b\n`-- c", OutlineTree.FromOutline("root\n  a\n    b\n  c").Render(true));

    [Fact]
    public void TabsCountAsFourSpacesAndBlankLinesAreSkipped() =>
        Assert.Equal("a\n`-- b\n    `-- c", OutlineTree.FromOutline("a\n\n\tb\n        c  \n").Render(true));

    [Fact]
    public void ADeeperIndentationOfAnyWidthNests() =>
        Assert.Equal("a\n`-- b\n    `-- c", OutlineTree.FromOutline("a\n b\n      c").Render(true));

    [Fact]
    public void AnUnevenDedentJoinsTheClosestShallowerLine() =>
        Assert.Equal("a\n|-- b\n`-- c", OutlineTree.FromOutline("a\n    b\n  c").Render(true));

    [Fact]
    public void AnIndentedFirstLineIsATopLevelNode() =>
        Assert.Equal("a\nb", OutlineTree.FromOutline("  a\nb").Render(true));

    [Fact]
    public void PathsMergeSharedPrefixes()
    {
        var tree = OutlineTree.FromPaths("src/a.cs\nsrc/b/c.cs\n/src/b/d.cs/\n\ntests//t.cs\n");

        Assert.Equal("src\n|-- a.cs\n`-- b\n    |-- c.cs\n    `-- d.cs\ntests\n`-- t.cs", tree.Render(true));
        Assert.Equal(7, tree.Count);
    }

    [Fact]
    public void CountCountsEveryNode() => Assert.Equal(3, OutlineTree.FromOutline("a\n b\nc").Count);

    [Theory]
    [InlineData("")]
    [InlineData("  \n\n")]
    public void NothingToDrawIsRefused(string text)
    {
        Assert.Contains("nothing to draw", Assert.Throws<FormatException>(() => OutlineTree.FromOutline(text)).Message);
        Assert.Contains("nothing to draw", Assert.Throws<FormatException>(() => OutlineTree.FromPaths(text)).Message);
    }

    [Fact]
    public void TooManyNodesAreRefused() =>
        Assert.Contains("at most 10000 nodes", Assert.Throws<FormatException>(() => OutlineTree.FromOutline(string.Join("\n", Enumerable.Repeat("x", 10_001)))).Message);

    [Fact]
    public void NullsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => OutlineTree.FromOutline(null!));
        Assert.Throws<ArgumentNullException>(() => OutlineTree.FromPaths(null!));
    }
}
