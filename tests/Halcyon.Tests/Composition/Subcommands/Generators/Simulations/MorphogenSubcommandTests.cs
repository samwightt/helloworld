using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class MorphogenSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new MorphogenSubcommand(), args);

    [Fact]
    public void ItDrawsAPatternAndReportsItsRecipe()
    {
        var (code, output, _) = Run("--width", "30", "--height", "12", "--steps", "1500", "--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(13, output.Split(Environment.NewLine).Length - 1);
        Assert.Contains("feed 0.0545, kill 0.062, 1500 steps: ", output);
    }

    [Theory]
    [InlineData("spots", "feed 0.035, kill 0.065")]
    [InlineData("coral", "feed 0.0545, kill 0.062")]
    [InlineData("mitosis", "feed 0.0367, kill 0.0649")]
    [InlineData("worms", "feed 0.078, kill 0.061")]
    public void PatternsSelectARecipe(string pattern, string expected) => Assert.Contains(expected, Run("--pattern", pattern, "--steps", "10", "--seed", "1").Out);

    [Fact]
    public void FeedAndKillOverrideThePattern() => Assert.Contains("feed 0.03, kill 0.06", Run("--pattern", "worms", "--feed", "0.03", "--kill", "0.06", "--steps", "10", "--seed", "1").Out);

    [Fact]
    public void TheSameSeedGivesTheSameDrawing() => Assert.Equal(Run("--steps", "200", "--seed", "2").Out, Run("--steps", "200", "--seed", "2").Out);

    [Theory]
    [InlineData("--pattern", "stripes")]
    [InlineData("--feed", "0.5")]
    [InlineData("--kill", "x")]
    [InlineData("--width", "5")]
    [InlineData("--steps", "-1")]
    [InlineData("--seed", "x")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
