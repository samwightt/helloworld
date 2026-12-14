using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class VoronoiSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new VoronoiSubcommand(), args);

    [Fact]
    public void ItDrawsASeededDiagramOfTheRequestedSize()
    {
        var first = Run("--seed", "3", "--width", "20", "--height", "8");

        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--seed", "3", "--width", "20", "--height", "8").Out);
        Assert.Equal(8, first.Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    [Fact]
    public void AreasListsEverySite()
    {
        var (_, output, _) = Run("--seed", "1", "--sites", "3", "--width", "10", "--height", "5", "--areas");

        Assert.Matches(@"a: \d+, b: \d+, c: \d+", output);
    }

    [Fact]
    public void BordersDrawsOnlyOutlines() => Assert.DoesNotContain("b", Run("--seed", "1", "--sites", "3", "--borders").Out);

    [Fact]
    public void AMetricCanBeChosen() => Assert.Equal(ExitCode.Success, Run("--metric", "manhattan", "--seed", "2").Code);

    [Theory]
    [InlineData("--metric", "taxicab")]
    [InlineData("--sites", "0")]
    [InlineData("--width", "2")]
    public void BadInputIsRefused(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }

    [Fact]
    public void MoreSitesThanCellsIsRefused() => Assert.Equal(ExitCode.Of(2), Run("--width", "4", "--height", "4", "--sites", "20").Code);
}
