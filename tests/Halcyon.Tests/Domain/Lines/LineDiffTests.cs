using Halcyon.Domain.Lines;

namespace Halcyon.Tests.Domain.Lines;

public class LineDiffTests
{
    private static string Diff(string before, string after) =>
        string.Join("/", LineDiff.Compute(LineSplitter.Split(before), LineSplitter.Split(after))
            .Select(line => (line.Kind switch { DiffKind.Removed => "-", DiffKind.Added => "+", _ => " " }) + line.Text));

    [Fact]
    public void IdenticalTextsAreAllShared() => Assert.Equal(" a/ b", Diff("a\nb", "a\nb"));

    [Fact]
    public void ItFindsAnAddition() => Assert.Equal(" a/+x/ b", Diff("a\nb", "a\nx\nb"));

    [Fact]
    public void ItFindsARemoval() => Assert.Equal(" a/-x/ b", Diff("a\nx\nb", "a\nb"));

    [Fact]
    public void ItFindsAChange() => Assert.Equal(" a/-b/+x/ c", Diff("a\nb\nc", "a\nx\nc"));

    [Fact]
    public void ItHandlesEmptyTexts()
    {
        Assert.Equal("", Diff("", ""));
        Assert.Equal("+a/+b", Diff("", "a\nb"));
        Assert.Equal("-a", Diff("a", ""));
    }

    [Fact]
    public void ItKeepsTheLongestCommonSubsequence() =>
        Assert.Equal("-a/ b/-c/ d/+e", Diff("a\nb\nc\nd", "b\nd\ne"));

    [Fact]
    public void ItDoesNotMatchRepeatedLinesTwice() => Assert.Equal(" x/+x/ y", Diff("x\ny", "x\nx\ny"));

    [Fact]
    public void BadInputIsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => LineDiff.Compute(null!, []));
        Assert.Throws<ArgumentNullException>(() => LineDiff.Compute([], null!));
        Assert.Throws<ArgumentException>(() => LineDiff.Compute(Enumerable.Repeat("a", LineDiff.MostLines + 1).ToList(), []));
    }
}
