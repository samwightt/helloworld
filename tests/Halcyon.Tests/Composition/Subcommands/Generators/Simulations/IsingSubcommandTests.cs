using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class IsingSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new IsingSubcommand(), args);

    [Fact]
    public void ItDrawsTheGridAndReportsItsState()
    {
        var (code, output, _) = Run("--size", "10", "--sweeps", "20", "--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(11, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("T = 2 (critical 2.269), 20 sweeps: magnetisation ", output);
    }

    [Fact]
    public void AColdOrderedMagnetStaysAllUp()
    {
        var output = Run("--size", "8", "--ordered", "--temperature", "0.3", "--sweeps", "50", "--seed", "1").Out;

        Assert.Contains("magnetisation 1, energy per spin -2", output);
    }

    [Fact]
    public void TheSameSeedGivesTheSameDrawing() => Assert.Equal(Run("--seed", "6", "--size", "12").Out, Run("--seed", "6", "--size", "12").Out);

    [Theory]
    [InlineData("--size", "3")]
    [InlineData("--temperature", "0")]
    [InlineData("--temperature", "x")]
    [InlineData("--sweeps", "-1")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
