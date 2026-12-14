using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class PermuteSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PermuteSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItListsEveryOrdering() =>
        Assert.Equal(["a b c", "a c b", "b a c", "b c a", "c a b", "c b a", "(6 in all)"], Lines(Run("a", "b", "c").Out));

    [Fact]
    public void CombinationsChooseSelections() =>
        Assert.Equal(["a,b", "a,c", "b,c", "(3 in all)"], Lines(Run("a", "b", "c", "--choose", "2", "--combinations", "--join", ",").Out));

    [Fact]
    public void TheLimitTruncatesButTheTotalIsStillReported() =>
        Assert.Equal(["1 2 3 4 5 6 7 8 9 10", "1 2 3 4 5 6 7 8 10 9", "(2 of 3628800 shown)"], Lines(Run("1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "--limit", "2").Out));

    [Fact]
    public void ChoosingZeroGivesOneEmptyLine() => Assert.Contains("(1 in all)", Run("a", "b", "--choose", "0").Out);

    [Theory]
    [InlineData]
    [InlineData("a", "b", "--choose", "3")]
    [InlineData("a", "b", "--choose", "x")]
    [InlineData("a", "--limit", "0")]
    [InlineData("a", "--limit", "10001")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
