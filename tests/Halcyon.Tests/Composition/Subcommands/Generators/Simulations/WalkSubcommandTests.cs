using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class WalkSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new WalkSubcommand(), args);

    [Fact]
    public void ItDrawsAWalkAndDescribesIt()
    {
        var (code, output, _) = Run("--steps", "300", "--seed", "2", "--width", "50", "--height", "16");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(17, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("random walk of 300 steps: ended ", output);
        Assert.Contains("(S start, E end, * revisited)", output);
    }

    [Fact]
    public void ASelfAvoidingWalkReportsBeingTrapped()
    {
        var output = Run("--steps", "100", "--self-avoiding", "--seed", "3").Out;

        Assert.Contains("self-avoiding walk of 35 steps (trapped)", output);
    }

    [Fact]
    public void WalksEstimateTheSpread()
    {
        var output = Run("--steps", "400", "--walks", "500", "--seed", "1").Out;

        Assert.Contains("500 random walks of 400 steps: root-mean-square distance 20.58 (square root of the steps is 20), 0 trapped", output);
        Assert.Single(output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "9").Out, Run("--seed", "9").Out);

    [Theory]
    [InlineData("--steps", "0")]
    [InlineData("--steps", "100001")]
    [InlineData("--walks", "-1")]
    [InlineData("--width", "3")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
