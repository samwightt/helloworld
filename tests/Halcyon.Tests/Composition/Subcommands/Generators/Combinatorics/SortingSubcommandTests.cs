using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class SortingSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SortingSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void BubbleSortShowsEachPass() =>
        Assert.Equal(
            ["5 2 4 1", "2 4 1 5   (pass 1: 3 swaps)", "2 1 4 5   (pass 2: 1 swap)", "1 2 4 5   (pass 3: 1 swap)", "sorted: 1 2 4 5", "6 comparisons, 5 swaps"],
            Lines(Run("5", "2", "4", "1").Out));

    [Fact]
    public void InsertionSortHasItsOwnNotes() =>
        Assert.Contains("1 2 4 5   (insert 1: moved 3 places)", Run("5", "2", "4", "1", "--algorithm", "insertion").Out);

    [Fact]
    public void SelectionSortReportsItsSwaps() =>
        Assert.Contains("6 comparisons, 1 swaps", Run("5", "2", "4", "1", "--algorithm", "selection").Out);

    [Fact]
    public void SortedInputIsSaidPlainly() => Assert.Equal(["1 2 3", "already sorted", "2 comparisons, 0 swaps"], Lines(Run("1", "2", "3").Out));

    [Fact]
    public void NegativeNumbersWorkAfterDoubleDash() => Assert.Contains("sorted: -2 -1", Run("--", "-1", "-2").Out);

    [Theory]
    [InlineData]
    [InlineData("1", "x")]
    [InlineData("1", "--algorithm", "bogus")]
    [InlineData("99999999999")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
