using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ElectSubcommandTests
{
    private const string Ballots = "42: Memphis > Nashville > Chattanooga > Knoxville\n26: Nashville > Chattanooga > Knoxville > Memphis\n15: Chattanooga > Knoxville > Nashville > Memphis\n17: Knoxville > Chattanooga > Nashville > Memphis\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Ballots, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new ElectSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItCountsByInstantRunoffByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        var lines = Lines(output);
        Assert.Equal("100 ballots, 4 candidates", lines[0]);
        Assert.Contains("Knoxville wins with 58 of 100 ballots in play", lines);
    }

    [Theory]
    [InlineData("plurality", "Memphis wins")]
    [InlineData("borda", "Nashville wins")]
    [InlineData("condorcet", "Nashville beats every other candidate")]
    [InlineData("IRV", "Knoxville wins with")]
    public void MethodChoosesTheCount(string method, string expected) => Assert.Contains(expected, Run(["--method", method]).Out);

    [Fact]
    public void NoWinnerIsAFailure()
    {
        var (code, output, _) = Run(["--method", "condorcet"], "A > B > C\nB > C > A\nC > A > B");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no Condorcet winner", output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Contains("3 ballots", Run(["votes.txt"], "", new() { ["votes.txt"] = "A > B\nA > B\nB > A\n" }).Out);

    [Fact]
    public void BadBallotsFail()
    {
        var (code, _, error) = Run([], "A > B > A");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("Line 1", error);
    }

    [Fact]
    public void AnUnknownMethodIsRefused()
    {
        var (code, _, error) = Run(["--method", "dictator"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon elect", error);
    }
}
