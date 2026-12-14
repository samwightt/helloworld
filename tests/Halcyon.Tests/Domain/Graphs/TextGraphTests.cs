using Halcyon.Domain.Graphs;

namespace Halcyon.Tests.Domain.Graphs;

public class TextGraphTests
{
    private const string Build = "# build order\napp -> lib\napp -> util\nlib -> core\nutil -> core\ncore\nlonely";

    [Fact]
    public void Parse_NumbersNodesByFirstAppearance() =>
        Assert.Equal(["app", "lib", "util", "core", "lonely"], TextGraph.Parse(Build).Nodes);

    [Fact]
    public void TopologicalOrder_PutsDependentsBeforeTheirTargets() =>
        Assert.Equal(["app", "lib", "util", "core", "lonely"], TextGraph.Parse(Build).TopologicalOrder());

    [Fact]
    public void TopologicalOrder_NamesACycle()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => TextGraph.Parse("a -> b\nb -> c\nc -> a").TopologicalOrder());

        Assert.Contains("a -> b -> c -> a", failure.Message);
    }

    [Fact]
    public void TopologicalOrder_TreatsUndirectedEdgesAsCycles() =>
        Assert.Throws<InvalidOperationException>(() => TextGraph.Parse("a -- b").TopologicalOrder());

    [Fact]
    public void ShortestPath_ChoosesTheCheapestRoute()
    {
        var graph = TextGraph.Parse("a -> b : 1\nb -> d : 5\na -> c : 2\nc -> d : 1\n");

        var (route, cost) = graph.ShortestPath("a", "d", false)!.Value;

        Assert.Equal(["a", "c", "d"], route);
        Assert.Equal(3, cost);
    }

    [Fact]
    public void ShortestPath_RespectsDirectionUnlessTold()
    {
        var graph = TextGraph.Parse("a -> b\nc -> b");

        Assert.Null(graph.ShortestPath("a", "c", false));
        Assert.Equal(["a", "b", "c"], graph.ShortestPath("a", "c", true)!.Value.Route);
    }

    [Fact]
    public void ShortestPath_FollowsBothWaysAlongUndirectedEdges() =>
        Assert.Equal(["c", "b", "a"], TextGraph.Parse("a -- b\nb -- c").ShortestPath("c", "a", false)!.Value.Route);

    [Fact]
    public void ShortestPath_OfANodeToItselfIsFree()
    {
        var (route, cost) = TextGraph.Parse("a -> b").ShortestPath("a", "a", false)!.Value;

        Assert.Equal(["a"], route);
        Assert.Equal(0, cost);
    }

    [Fact]
    public void ShortestPath_RejectsUnknownNodes() =>
        Assert.Throws<ArgumentException>(() => TextGraph.Parse("a -> b").ShortestPath("a", "z", false));

    [Fact]
    public void Components_GroupConnectedNodesIgnoringDirection() =>
        Assert.Equal(["a b c", "d e", "f"], TextGraph.Parse("a -> b\nc -> b\nd -- e\nf").Components().Select(group => string.Join(' ', group)));

    [Theory]
    [InlineData("a ->")]
    [InlineData("-> b")]
    [InlineData("a -> b : x")]
    [InlineData("a -> b : -1")]
    public void Parse_RejectsMalformedEdges(string text) => Assert.Throws<FormatException>(() => TextGraph.Parse(text));

    [Fact]
    public void Parse_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => TextGraph.Parse(null!));

    [Fact]
    public void Parse_OfNothingIsAnEmptyGraph()
    {
        var graph = TextGraph.Parse("\n# nothing\n");

        Assert.Empty(graph.Nodes);
        Assert.Empty(graph.TopologicalOrder());
        Assert.Empty(graph.Components());
    }

    [Fact]
    public void ABipartiteGraphNeedsTwoColors()
    {
        var colors = TextGraph.Parse("a -- b\nb -- c\nc -- d\nd -- a\n").Coloring();

        Assert.Equal(["a c", "b d"], colors.Select(group => string.Join(' ', group)));
    }

    [Fact]
    public void ATriangleNeedsThreeAndAnIsolatedNodeJoinsTheFirstColor()
    {
        var colors = TextGraph.Parse("a -- b\nb -- c\nc -- a\nz\n").Coloring();

        Assert.Equal(3, colors.Count);
        Assert.Equal(["a z", "b", "c"], colors.Select(group => string.Join(' ', group)));
    }

    [Fact]
    public void AnOddCycleNeedsThreeAndTheFiveWheelNeedsFour()
    {
        Assert.Equal(3, TextGraph.Parse("a -- b\nb -- c\nc -- d\nd -- e\ne -- a\n").Coloring().Count);
        Assert.Equal(4, TextGraph.Parse("a -- b\nb -- c\nc -- d\nd -- e\ne -- a\nh -- a\nh -- b\nh -- c\nh -- d\nh -- e\n").Coloring().Count);
    }

    [Fact]
    public void NeighboursNeverShareAColorEvenWhenEdgesAreDirected()
    {
        var graph = TextGraph.Parse("a -> b\nb -> c\nc -> a\nc -> d\nd -> e\ne -> b\n");
        var colors = graph.Coloring();
        int ColorOf(string node) => colors.Select((group, color) => (group, color)).First(pair => pair.group.Contains(node)).color;

        foreach (var (from, to) in new[] { ("a", "b"), ("b", "c"), ("c", "a"), ("c", "d"), ("d", "e"), ("e", "b") })
        {
            Assert.NotEqual(ColorOf(from), ColorOf(to));
        }
    }

    [Fact]
    public void AnEmptyGraphNeedsNoColorsAndASelfLoopCannotBeColored()
    {
        Assert.Empty(TextGraph.Parse(string.Empty).Coloring());
        Assert.Throws<InvalidOperationException>(() => TextGraph.Parse("a -> a\n").Coloring());
    }

    [Fact]
    public void PageRankScoresAddUpToOneAndFavourTheMostLinkedNode()
    {
        var ranks = TextGraph.Parse("A -> B\nB -> C\nC -> A\nD -> C\nE -> C\nC -> F").PageRank(0.85);

        Assert.Equal(1, ranks.Sum(rank => rank.Score), 9);
        Assert.Equal("C", ranks[0].Node);
        Assert.Equal(ranks.First(rank => rank.Node == "A").Score, ranks.First(rank => rank.Node == "F").Score, 9);
        Assert.Equal(ranks.First(rank => rank.Node == "D").Score, ranks.First(rank => rank.Node == "E").Score, 9);
    }

    [Fact]
    public void ASymmetricCycleRanksEveryNodeEqually() =>
        Assert.All(TextGraph.Parse("A -> B\nB -> C\nC -> A").PageRank(0.85), rank => Assert.Equal(1.0 / 3, rank.Score, 9));

    [Fact]
    public void ZeroDampingIgnoresTheEdges() =>
        Assert.All(TextGraph.Parse("A -> B\nB -> B\nC").PageRank(0), rank => Assert.Equal(1.0 / 3, rank.Score, 9));

    [Fact]
    public void WeightsSteerTheSurfer()
    {
        var ranks = TextGraph.Parse("A -> B : 9\nA -> C : 1\nB -> A\nC -> A").PageRank(0.85);

        Assert.True(ranks.First(rank => rank.Node == "B").Score > 2 * ranks.First(rank => rank.Node == "C").Score);
    }

    [Fact]
    public void PageRankRefusesBadDampingAndEmptyGraphs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TextGraph.Parse("A -> B").PageRank(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextGraph.Parse("A -> B").PageRank(-0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextGraph.Parse(string.Empty).PageRank(0.85));
    }
}
