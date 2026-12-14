using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class GraphSubcommandTests
{
    private const string Build = "app -> lib\napp -> util\nlib -> core\nutil -> core\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Build, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new GraphSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItSortsInDependencyOrderByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["app", "lib", "util", "core"], Lines(output));
    }

    [Fact]
    public void FromAndToFindTheCheapestRoute() =>
        Assert.Equal(["a -> c -> d (cost 3)"], Lines(Run(["--from", "a", "--to", "d"], "a -> b : 1\nb -> d : 5\na -> c : 2\nc -> d : 1").Out));

    [Fact]
    public void UndirectedIgnoresEdgeDirection() =>
        Assert.Equal(["a -> b -> c (cost 2)"], Lines(Run(["--from", "a", "--to", "c", "--undirected"], "a -> b\nc -> b").Out));

    [Fact]
    public void ComponentsGroupsConnectedNodes() =>
        Assert.Equal(["a b", "c"], Lines(Run(["--mode", "components"], "a -> b\nc").Out));

    [Fact]
    public void ColorPrintsTheChromaticNumberAndEachColorClass()
    {
        Assert.Equal(["3 colors", "1: a", "2: b", "3: c"], Lines(Run(["--mode", "color"], "a -- b\nb -- c\nc -- a\n").Out));
        Assert.Equal(["1 color", "1: x"], Lines(Run(["--mode", "color"], "x\n").Out));
    }

    [Fact]
    public void ColorRefusesASelfLoop() => Assert.NotEqual(ExitCode.Success, Run(["--mode", "color"], "a -> a\n").Code);

    [Fact]
    public void ACycleFailsNamingIt()
    {
        var (code, _, error) = Run([], "a -> b\nb -> a");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cycle: a -> b -> a", error);
    }

    [Fact]
    public void NoRouteFails()
    {
        var (code, _, error) = Run(["--from", "core", "--to", "app"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no route", error);
    }

    [Fact]
    public void AnUnknownNodeFails() => Assert.Equal(ExitCode.Failure, Run(["--from", "nope", "--to", "app"]).Code);

    [Fact]
    public void ABadEdgeFails()
    {
        var (code, _, error) = Run([], "a ->");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("Line 1", error);
    }

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["x", "y"], Lines(Run(["g.txt"], "", new() { ["g.txt"] = "x -> y" }).Out));

    [Fact]
    public void MstModeListsTheTreeAndItsWeight()
    {
        var (code, output, _) = Run(["--mode", "mst"], "a -- b : 4\na -- c : 1\nb -- c : 2\nc -- d : 5\nb -- d : 3");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["a -- c : 1", "b -- c : 2", "b -- d : 3", "total weight 6"], Lines(output));
    }

    [Fact]
    public void FlowModeListsTheCarryingEdgesAndTheTotal()
    {
        var (code, output, _) = Run(["--mode", "flow", "--from", "s", "--to", "t"], "s -> a : 10\ns -> b : 5\na -> b : 15\na -> t : 5\nb -> t : 10");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("a -> b : 5/15", Lines(output));
        Assert.Equal("maximum flow 15", Lines(output)[^1]);
    }

    [Fact]
    public void FlowModeFailsOnAnUnknownNode() => Assert.Equal(ExitCode.Failure, Run(["--mode", "flow", "--from", "s", "--to", "zz"], "s -> t").Code);

    [Fact]
    public void RankModeListsNodesByPageRank()
    {
        var (code, output, _) = Run(["--mode", "rank"], "A -> B\nB -> C\nC -> A\nD -> C\nE -> C\nC -> F");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["0.3165  C", "0.2093  B", "0.1858  A", "0.1858  F", "0.0513  D", "0.0513  E"], Lines(output));
    }

    [Fact]
    public void DampingChangesTheScores() =>
        Assert.StartsWith("0.1667", Lines(Run(["--mode", "rank", "--damping", "0"], "A -> B\nB -> C\nC -> A\nD -> A\nE -> A\nF -> A").Out)[0]);

    [Theory]
    [InlineData("--mode", "path")]
    [InlineData("--damping", "0.5")]
    [InlineData("--mode", "flow")]
    [InlineData("--mode", "flow", "--from", "a", "--to", "b", "--undirected")]
    [InlineData("--mode", "mst", "--from", "a", "--to", "b")]
    [InlineData("--mode", "rank", "--damping", "1")]
    [InlineData("--mode", "rank", "--damping", "x")]
    [InlineData("--from", "a")]
    [InlineData("--mode", "sort", "--from", "a", "--to", "b")]
    [InlineData("--mode", "components", "--undirected")]
    [InlineData("--mode", "tour")]
    public void ItRefusesBadOptionCombinations(params string[] args)
    {
        var (code, _, error) = Run(args);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon graph", error);
    }
}
