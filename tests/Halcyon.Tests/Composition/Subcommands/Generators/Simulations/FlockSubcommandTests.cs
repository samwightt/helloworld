using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class FlockSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new FlockSubcommand(), args);

    [Fact]
    public void ItPrintsOneSnapshotWithItsAlignment()
    {
        var (code, output, _) = Run("--seed", "4", "--height", "12", "--width", "40", "--steps", "100");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(13, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("step 100, alignment ", output);
    }

    [Fact]
    public void FramesShowTheFlockAtEvenlySpacedSteps()
    {
        var output = Run("--seed", "4", "--frames", "3", "--steps", "90").Out;

        Assert.Contains("step 30,", output);
        Assert.Contains("step 60,", output);
        Assert.Contains("step 90,", output);
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "8").Out, Run("--seed", "8").Out);

    [Fact]
    public void ZeroStepsShowTheScatteredStart() => Assert.Contains("step 0, alignment ", Run("--seed", "1", "--steps", "0").Out);

    [Theory]
    [InlineData("--boids", "1")]
    [InlineData("--boids", "401")]
    [InlineData("--steps", "-1")]
    [InlineData("--frames", "0")]
    [InlineData("--width", "3")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
