using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class PartitionSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PartitionSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItCountsAndListsEveryPartition() =>
        Assert.Equal(["5: 7 partitions", "  5", "  4 + 1", "  3 + 2", "  3 + 1 + 1", "  2 + 2 + 1", "  2 + 1 + 1 + 1", "  1 + 1 + 1 + 1 + 1"], Lines(Run("5").Out));

    [Fact]
    public void LimitZeroOnlyCounts() => Assert.Equal(["100: 190569292 partitions"], Lines(Run("100", "--limit", "0").Out));

    [Fact]
    public void ALimitSaysHowManyAreHidden() => Assert.Equal(["10: 42 partitions", "  10", "  9 + 1", "  … and 40 more"], Lines(Run("10", "--limit", "2").Out));

    [Fact]
    public void DistinctAndLargestCombine() =>
        Assert.Equal(["10: 5 distinct partitions", "  6 + 4", "  6 + 3 + 1", "  5 + 4 + 1", "  5 + 3 + 2", "  4 + 3 + 2 + 1"], Lines(Run("10", "--distinct", "--largest", "6").Out));

    [Fact]
    public void ZeroAndOneAreSingular() => Assert.Equal(["0: 1 partition", "  (empty)"], Lines(Run("0").Out));

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("1001")]
    [InlineData("5", "--largest", "0")]
    [InlineData("5", "--limit", "-1")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
