using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class LorenzSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new LorenzSubcommand(), args);

    [Fact]
    public void ItDrawsTheAttractorAtTheRequestedSize()
    {
        var (code, output, _) = Run("--width", "40", "--height", "15", "--steps", "10000");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(15, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("@", output);
    }

    [Fact]
    public void TheDrawingIsDeterministic() => Assert.Equal(Run("--steps", "2000").Out, Run("--steps", "2000").Out);

    [Fact]
    public void PlanesDiffer() => Assert.NotEqual(Run("--steps", "4000", "--plane", "xz").Out, Run("--steps", "4000", "--plane", "xy").Out);

    [Fact]
    public void ParametersChangeTheShape() => Assert.NotEqual(Run("--steps", "4000").Out, Run("--steps", "4000", "--rho", "20").Out);

    [Fact]
    public void ADivergingSystemExitsOne()
    {
        var (code, _, error) = Run("--dt", "0.05", "--rho", "900", "--steps", "20000");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Contains("diverged", error);
    }

    [Theory]
    [InlineData("--plane", "ab")]
    [InlineData("--steps", "-1")]
    [InlineData("--dt", "0")]
    [InlineData("--width", "3")]
    [InlineData("--rho", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
