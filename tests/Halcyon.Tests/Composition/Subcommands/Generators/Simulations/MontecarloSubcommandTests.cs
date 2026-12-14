using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class MontecarloSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new MontecarloSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItShowsTheEstimateSettlingAndTheExactValue()
    {
        var lines = Lines(Run("pi", "--trials", "1000", "--seed", "1").Out);
        Assert.StartsWith("pi: pi, from darts", lines[0]);
        Assert.Contains("1 trials:", lines[1]);
        Assert.Contains("1000 trials:", lines[4]);
        Assert.StartsWith("  exact: 3.14159 (off by ", lines[5]);
    }

    [Fact]
    public void TheSameSeedRepeatsExactly() => Assert.Equal(Run("monty", "--trials", "500", "--seed", "3").Out, Run("monty", "--trials", "500", "--seed", "3").Out);

    [Fact]
    public void SeveralExperimentsRunInOrder() =>
        Assert.Equal(["pi:", "birthday:", "coupon:"], Lines(Run("pi", "birthday", "coupon", "--trials", "10", "--seed", "1").Out).Where(line => !line.StartsWith(' ')).Select(line => line.Split(' ')[0]));

    [Fact]
    public void SizeSetsTheBirthdayGroup() => Assert.Contains("two of 40 people", Run("birthday", "--size", "40", "--trials", "10", "--seed", "1").Out);

    [Fact]
    public void SizeSetsTheCouponCount() => Assert.Contains("all 5 coupons", Run("coupon", "--size", "5", "--trials", "10", "--seed", "1").Out);

    [Fact]
    public void ExperimentNamesIgnoreCase() => Assert.StartsWith("monty:", Run("MONTY", "--trials", "5", "--seed", "1").Out);

    [Theory]
    [InlineData]
    [InlineData("roulette")]
    [InlineData("pi", "--trials", "0")]
    [InlineData("pi", "--trials", "10000001")]
    [InlineData("pi", "--seed", "x")]
    [InlineData("birthday", "--size", "1")]
    [InlineData("birthday", "--size", "366")]
    [InlineData("coupon", "--size", "0")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
