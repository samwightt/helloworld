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
}
