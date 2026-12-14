using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class RpnSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new RpnSubcommand(), args);

    [Fact]
    public void ItConvertsToPostfix() => Assert.Equal("3 4 2 * +" + Environment.NewLine, Run("3 + 4 * 2").Out);

    [Fact]
    public void WordsOfTheExpressionMayBeSeparateArguments() => Assert.Equal("3 4 +" + Environment.NewLine, Run("3", "+", "4").Out);

    [Fact]
    public void StepsShowTheStackAndTheResult()
    {
        var lines = Run("3 + 4", "--steps").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["3 4 +", "3    [3]", "4    [3, 4]", "+    [7]", "= 7"], lines);
    }

    [Fact]
    public void DoubleDashLetsAnExpressionStartWithAMinus() => Assert.Equal("2 neg 3 +" + Environment.NewLine, Run("--", "-2 + 3").Out);

    [Fact]
    public void EvalEvaluatesPostfix() => Assert.Equal("= 14" + Environment.NewLine, Run("--eval", "3 4 + 2 *").Out);

    [Fact]
    public void EvalWithStepsShowsOnlyTheTrace()
    {
        var lines = Run("--eval", "2 3 ^", "--steps").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["2    [2]", "3    [2, 3]", "^    [8]", "= 8"], lines);
    }

    [Theory]
    [InlineData]
    [InlineData("3 +")]
    [InlineData("--eval", "3 +")]
    [InlineData("--eval", "1 0 /")]
    public void BadInputIsAUsageError(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
