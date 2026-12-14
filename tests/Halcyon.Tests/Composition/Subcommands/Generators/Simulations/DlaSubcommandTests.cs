using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class DlaSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new DlaSubcommand(), args);

    [Fact]
    public void ItGrowsADeterministicCluster()
    {
        var first = Run("--seed", "2", "--width", "21", "--height", "11", "--particles", "50");

        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--seed", "2", "--width", "21", "--height", "11", "--particles", "50").Out);
        Assert.Contains("@", first.Out);
    }

    [Fact]
    public void PlainDrawsHashes()
    {
        var (_, output, _) = Run("--seed", "2", "--width", "21", "--height", "11", "--particles", "50", "--plain");

        Assert.Contains("#", output);
        Assert.DoesNotContain("@", output);
    }

    [Fact]
    public void NoParticlesLeavesJustTheSeed()
    {
        var (_, output, _) = Run("--width", "9", "--height", "9", "--particles", "0");

        Assert.Equal(1, output.Count(c => c == '@'));
    }

    [Theory]
    [InlineData("--width", "3")]
    [InlineData("--stickiness", "0")]
    [InlineData("--particles", "99999")]
    public void BadInputIsRefused(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }
}
