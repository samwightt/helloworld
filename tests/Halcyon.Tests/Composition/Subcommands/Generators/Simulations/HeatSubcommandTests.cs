using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class HeatSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new HeatSubcommand(), args);

    [Fact]
    public void ItPrintsASnapshotWithThePeakAndTotalHeat()
    {
        var (code, output, _) = Run("--size", "12", "--steps", "20", "--seed", "1", "--spots", "2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(13, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("step 20: peak ", output);
        Assert.Contains("total heat 200", output);
    }

    [Fact]
    public void FramesShowEvenlySpacedSteps()
    {
        var output = Run("--frames", "3", "--steps", "90", "--seed", "2").Out;

        Assert.Contains("step 30:", output);
        Assert.Contains("step 60:", output);
        Assert.Contains("step 90:", output);
    }

    [Fact]
    public void AnInsulatedEdgeKeepsAllTheHeatAndAColdOneDrainsIt()
    {
        Assert.Contains("total heat 300", Run("--edge", "insulated", "--steps", "400", "--seed", "1").Out);
        Assert.DoesNotContain("total heat 300", Run("--edge", "cold", "--steps", "400", "--seed", "1").Out);
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "5").Out, Run("--seed", "5").Out);

    [Theory]
    [InlineData("--size", "4")]
    [InlineData("--spots", "0")]
    [InlineData("--edge", "warm")]
    [InlineData("--steps", "-1")]
    [InlineData("--frames", "0")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
