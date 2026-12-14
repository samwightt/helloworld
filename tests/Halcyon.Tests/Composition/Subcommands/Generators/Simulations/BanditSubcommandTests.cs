using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class BanditSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BanditSubcommand(), args);

    [Fact]
    public void ItRacesEveryStrategyOnTheDefaultArms()
    {
        var (code, output, _) = Run("--seed", "1", "--rounds", "2000");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("3 arms (win chances 0.2, 0.5, 0.7), 2000 pulls each", output);
        Assert.Contains("random", output);
        Assert.Contains("epsilon-greedy", output);
        Assert.Contains("ucb1", output);
        Assert.Contains("thompson", output);
        Assert.Equal(5, output.TrimEnd().Split(Environment.NewLine).Length);
    }

    [Fact]
    public void ArmsCanBeGiven() => Assert.Contains("2 arms (win chances 0.1, 0.9)", Run("--arm", "0.1", "--arm", "0.9", "--rounds", "100").Out);

    [Fact]
    public void TheSameSeedGivesTheSameOutput() => Assert.Equal(Run("--seed", "3").Out, Run("--seed", "3").Out);

    [Theory]
    [InlineData("--arm", "2")]
    [InlineData("--arm", "x")]
    [InlineData("--arm", "0.5")]
    [InlineData("--rounds", "0")]
    [InlineData("--epsilon", "2")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
