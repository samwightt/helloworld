using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class PowerSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PowerSubcommand(), args);

    [Fact]
    public void ItPlansASampleSize()
    {
        var (code, output, _) = Run("--effect", "0.5");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("two-sample t-test needs 6", output);
        Assert.Contains("per group", output);
        Assert.Contains("d = 0.5", output);
    }

    [Fact]
    public void NGivesThePower()
    {
        var (code, output, _) = Run("--effect", "0.5", "--n", "64");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("with 64 per group detects d = 0.5", output);
        Assert.Contains("power 79.9%", output);
    }

    [Fact]
    public void OneSampleNeedsFewer() => Assert.Contains("one-sample (or paired) t-test needs 3", Run("--effect", "0.5", "--one-sample").Out);

    [Theory]
    [InlineData]
    [InlineData("--effect", "0")]
    [InlineData("--effect", "50")]
    [InlineData("--effect", "0.5", "--n", "1")]
    [InlineData("--effect", "0.5", "--n", "10", "--power", "0.9")]
    [InlineData("--effect", "0.5", "--alpha", "0.9")]
    [InlineData("--effect", "0.5", "--power", "0.99999")]
    public void BadOptionsExitTwo(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);

    [Fact]
    public void AnUndetectableEffectExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("--effect", "0.001").Code);
}
