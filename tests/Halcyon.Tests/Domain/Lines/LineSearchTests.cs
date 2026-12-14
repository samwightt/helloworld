using Halcyon.Domain.Lines;

namespace Halcyon.Tests.Domain.Lines;

public class LineSearchTests
{
    private static readonly string[] Lines = ["alpha", "beta", "gamma", "delta", "epsilon", "zeta", "eta"];

    private static IEnumerable<string> Found(Func<string, bool> test, bool invert = false, int context = 0, bool numbered = false) =>
        LineSearch.Format(LineSearch.Find(Lines, test, invert, context), numbered, context > 0);

    [Fact]
    public void ItKeepsTheHits() => Assert.Equal(["beta", "zeta", "eta"], Found(line => line.EndsWith("eta")));

    [Fact]
    public void ItInvertsTheTest() => Assert.Equal(["alpha", "gamma", "delta", "epsilon"], Found(line => line.EndsWith("eta"), invert: true));

    [Fact]
    public void ItNumbersHitsWithColons() => Assert.Equal(["2:beta", "6:zeta", "7:eta"], Found(line => line.EndsWith("eta"), numbered: true));

    [Fact]
    public void ContextAddsNeighboursMarkedWithDashes() =>
        Assert.Equal(["2-beta", "3:gamma", "4-delta"], Found(line => line == "gamma", context: 1, numbered: true));

    [Fact]
    public void ContextGroupsApartAreSeparated() =>
        Assert.Equal(["alpha", "beta", "--", "zeta", "eta"], Found(line => line is "alpha" or "eta", context: 1));

    [Fact]
    public void OverlappingContextMergesWithoutSeparators() =>
        Assert.Equal(["beta", "gamma", "delta", "epsilon"], Found(line => line is "gamma" or "delta", context: 1));

    [Fact]
    public void ContextNearTheEdgesIsClipped() => Assert.Equal(["alpha", "beta", "gamma"], Found(line => line == "alpha", context: 2));

    [Fact]
    public void NothingMatchingGivesNothing() => Assert.Empty(Found(_ => false, context: 3));

    [Fact]
    public void NegativeContextIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LineSearch.Find(Lines, _ => true, false, -1));
}
