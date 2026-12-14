using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ChainSubcommandTests
{
    private const string Weather = "sunny -> sunny : 0.8\nsunny -> rainy : 0.2\nrainy -> sunny : 0.4\nrainy -> rainy : 0.6\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ChainSubcommand(), args, input);

    [Fact]
    public void ByDefaultItShowsTheLongRunShares()
    {
        var (code, output, _) = Run(Weather);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("sunny |", output);
        Assert.Contains("66.7", output);
        Assert.Contains("33.3", output);
        Assert.Contains("long-run percent", output);
    }

    [Fact]
    public void StepsShowWhereAWalkerIsAfterThem()
    {
        var output = Run(Weather, "--from", "rainy", "--steps", "1").Out;

        Assert.Contains("sunny | ", output);
        Assert.Contains(" 40", output);
        Assert.Contains("after 1 step(s) from rainy", output);
    }

    [Fact]
    public void WalkPrintsAPathFromTheStartingNode()
    {
        var line = Run(Weather, "--from", "sunny", "--walk", "5", "--seed", "3").Out.TrimEnd();

        Assert.StartsWith("sunny", line);
        Assert.Equal(6, line.Split(" -> ").Length);
    }

    [Fact]
    public void AbsorbingNodesAreNamed() => Assert.Contains("absorbing (never left): c", Run("a -> b\nb -> c\n").Out);

    [Fact]
    public void TheSameSeedGivesTheSameWalk() =>
        Assert.Equal(Run(Weather, "--from", "sunny", "--walk", "20", "--seed", "9").Out, Run(Weather, "--from", "sunny", "--walk", "20", "--seed", "9").Out);

    [Theory]
    [InlineData("--steps", "3")]
    [InlineData("--walk", "3")]
    [InlineData("--from", "sunny", "--steps", "3", "--walk", "3")]
    [InlineData("--from", "nowhere", "--steps", "3")]
    [InlineData("--from", "sunny", "--steps", "-1")]
    [InlineData("--from", "sunny", "--walk", "10001")]
    [InlineData("--from", "sunny", "--steps", "x")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(Weather, args).Code);

    [Fact]
    public void AnEmptyGraphIsRefused() => Assert.Equal(ExitCode.Of(2), Run(string.Empty).Code);
}
