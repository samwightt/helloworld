using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class DyckSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new DyckSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItCountsAndListsEveryString() =>
        Assert.Equal(["3: 5 balanced strings", "  ((()))", "  (()())", "  (())()", "  ()(())", "  ()()()"], Lines(Run("3").Out));

    [Fact]
    public void DrawAddsMountains() =>
        Assert.Equal(["1: 1 balanced string", "  ()", "    /\\"], Lines(Run("1", "--draw").Out));

    [Fact]
    public void LimitZeroOnlyCounts() => Assert.Equal(["100: 896519947090131496687170070074100632420837521538745909320 balanced strings"], Lines(Run("100", "--limit", "0").Out));

    [Fact]
    public void IndexPicksOneString() => Assert.Equal(["4: 14 balanced strings", "  ((()))()"], Lines(Run("4", "--index", "3").Out));

    [Fact]
    public void ZeroPairsIsEmpty() => Assert.Equal(["0: 1 balanced string", "  (empty)"], Lines(Run("0").Out));

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("201")]
    [InlineData("4", "--index", "14")]
    [InlineData("4", "--index", "x")]
    [InlineData("4", "--index", "1", "--limit", "2")]
    [InlineData("4", "--limit", "-1")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
