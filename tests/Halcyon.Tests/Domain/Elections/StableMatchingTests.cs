using Halcyon.Domain.Elections;

namespace Halcyon.Tests.Domain.Elections;

public class StableMatchingTests
{
    private const string Classic = "Ann: X > Y > Z\nBob: Y > X > Z\nCy: X > Y > Z\n\nX: Bob > Ann > Cy\nY: Ann > Bob > Cy\nZ: Ann > Bob > Cy\n";

    [Fact]
    public void TheProposingGroupGetsItsBestStableMatch()
    {
        var pairs = StableMatching.Parse(Classic).Solve(false);

        Assert.Equal(["Ann-X", "Bob-Y", "Cy-Z"], pairs.Select(pair => $"{pair.First}-{pair.Second}"));
        Assert.Equal([1, 1, 3], pairs.Select(pair => pair.FirstRank));
        Assert.Equal([2, 2, 3], pairs.Select(pair => pair.SecondRank));
    }

    [Fact]
    public void LettingTheOtherGroupProposeFlipsWhoIsFavoured()
    {
        var pairs = StableMatching.Parse(Classic).Solve(true);

        Assert.Equal(["Ann-Y", "Bob-X", "Cy-Z"], pairs.Select(pair => $"{pair.First}-{pair.Second}"));
        Assert.Equal([1, 1, 3], pairs.Select(pair => pair.SecondRank).Order());
    }

    [Fact]
    public void BothSolutionsAreStable()
    {
        var problem = StableMatching.Parse(Classic);

        Assert.Empty(problem.BlockingPairs(problem.Solve(false)));
        Assert.Empty(problem.BlockingPairs(problem.Solve(true)));
    }

    [Fact]
    public void ABadMatchingHasBlockingPairs()
    {
        var problem = StableMatching.Parse("a: x > y\nb: x > y\n\nx: a > b\ny: a > b\n");
        var bad = new[] { new MatchedPair("a", "y", 2, 1), new MatchedPair("b", "x", 1, 2) };

        Assert.Equal([("a", "x")], problem.BlockingPairs(bad));
    }

    [Fact]
    public void ARandomGroupAlwaysComesOutStable()
    {
        var random = new Random(5);
        string Block(string prefix, string other) => string.Join('\n', Enumerable.Range(0, 12).Select(i => $"{prefix}{i}: " + string.Join(" > ", Enumerable.Range(0, 12).OrderBy(_ => random.Next()).Select(j => $"{other}{j}"))));
        var problem = StableMatching.Parse(Block("m", "w") + "\n\n" + Block("w", "m"));

        Assert.Equal(12, problem.Size);
        Assert.Empty(problem.BlockingPairs(problem.Solve(false)));
        Assert.Empty(problem.BlockingPairs(problem.Solve(true)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a: x\n")]
    [InlineData("a: x\n\nx: a\ny: a\n")]
    [InlineData("a x\n\nx: a\n")]
    [InlineData("a: x > x\n\nx: a\n")]
    [InlineData("a: y\n\nx: a\n")]
    [InlineData("a: a\n\na: a\n")]
    [InlineData("a: x\na: x\n\nx: a\n")]
    public void MalformedProblemsAreRefused(string text) => Assert.Throws<FormatException>(() => StableMatching.Parse(text));

    [Fact]
    public void CommentsAndExtraBlankLinesAreIgnored() => Assert.Equal(1, StableMatching.Parse("# hi\n\n\na: x # note\n\n\nx: a\n\n").Size);
}
