using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class PairListTests
{
    [Fact]
    public void TryRead_SplitsAndTrimsPairs()
    {
        Assert.True(PairList.TryRead("a=b, c = d", "--x", "l=r", out var pairs, out var problem));
        Assert.Equal([("a", "b"), ("c", "d")], pairs);
        Assert.Null(problem);
    }

    [Theory]
    [InlineData("a", "a")]
    [InlineData("a=", "a=")]
    [InlineData("=b", "=b")]
    [InlineData("a=b=c", "a=b=c")]
    [InlineData("a=b,,c=d", "")]
    public void TryRead_NamesTheBadPair(string text, string shown)
    {
        Assert.False(PairList.TryRead(text, "--x", "l=r", out var pairs, out var problem));
        Assert.Empty(pairs);
        Assert.Equal($"--x needs comma-separated l=r pairs, not '{shown}'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => PairList.TryRead(null!, "--x", "l=r", out _, out _));
        Assert.Throws<ArgumentNullException>(() => PairList.TryRead("a=b", null!, "l=r", out _, out _));
        Assert.Throws<ArgumentNullException>(() => PairList.TryRead("a=b", "--x", null!, out _, out _));
    }
}
