using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class CoinsSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CoinsSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItMakesChange() => Assert.Equal(["63: 25 25 10 1 1 1 (6 coins)"], Lines(Run("63").Out));

    [Fact]
    public void SeveralAmountsPrintInOrder() =>
        Assert.Equal(["0: no coins", "25: 25 (1 coin)"], Lines(Run("0", "25").Out));

    [Fact]
    public void WaysAreCounted() => Assert.Equal(["100: 25 25 25 25 (4 coins)", "  ways: 242"], Lines(Run("100", "--ways").Out));

    [Fact]
    public void ItShowsWhereGreedyIsWorse() =>
        Assert.Equal(["6: 3 3 (2 coins)", "  greedy needs 3 coins: 4 1 1"], Lines(Run("6", "--with", "1,3,4").Out));

    [Fact]
    public void ItReportsWhenGreedyGetsStuck() => Assert.Contains("greedy gets stuck", Run("6", "--with", "3,4").Out);

    [Fact]
    public void ItReportsAnImpossibleAmount() => Assert.Equal(["3: impossible"], Lines(Run("3", "--with", "2,5").Out));

    [Theory]
    [InlineData]
    [InlineData("abc")]
    [InlineData("1000001")]
    [InlineData("5", "--with", "0")]
    [InlineData("5", "--with", "1,x")]
    [InlineData("5", "--with", "")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
