using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class ChaosSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new ChaosSubcommand(), args);

    [Fact]
    public void ItDrawsADeterministicFractalOfTheRequestedHeight()
    {
        var first = Run("--seed", "2", "--points", "3000", "--width", "30", "--height", "15");

        Assert.Equal(ExitCode.Success, first.Code);
        Assert.Equal(first.Out, Run("--seed", "2", "--points", "3000", "--width", "30", "--height", "15").Out);
        Assert.Equal(15, first.Out.Split(Environment.NewLine).Length - 1);
    }

    [Fact]
    public void NoPointsDrawsABlankGrid() => Assert.True(string.IsNullOrWhiteSpace(Run("--points", "0", "--height", "8", "--width", "8").Out));

    [Fact]
    public void OtherPolygonsAndTheNoRepeatFlagWork() =>
        Assert.Equal(ExitCode.Success, Run("--sides", "5", "--ratio", "62", "--no-repeat", "--seed", "1", "--points", "2000").Code);

    [Theory]
    [InlineData("--sides", "2")]
    [InlineData("--ratio", "95")]
    [InlineData("--points", "-1")]
    [InlineData("--width", "3")]
    public void BadInputIsRefused(string option, string value)
    {
        var (code, _, error) = Run(option, value);

        Assert.Equal(ExitCode.Of(2), code);
        Assert.Contains("Usage", error);
    }
}
