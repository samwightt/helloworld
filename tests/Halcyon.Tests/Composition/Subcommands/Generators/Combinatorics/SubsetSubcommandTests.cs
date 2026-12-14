using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class SubsetSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new SubsetSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItListsSelectionsAndTheirCount() =>
        Assert.Equal(["3 + 4 + 2 = 9", "4 + 5 = 9", "(2 selections)"], Lines(Run("3", "34", "4", "12", "5", "2", "--target", "9").Out));

    [Fact]
    public void TheLimitTruncatesAndReportsTheTotal() =>
        Assert.Equal(["1 + 1 = 2", "1 + 1 = 2", "(2 of 6 selections shown)"], Lines(Run("1", "1", "1", "1", "--target", "2", "--limit", "2").Out));

    [Fact]
    public void ASingleSelectionIsSingular() => Assert.Equal(["5 = 5", "(1 selection)"], Lines(Run("5", "--target", "5").Out));

    [Fact]
    public void NoSolutionIsSaidPlainly() => Assert.Equal(["no selection adds up to the target"], Lines(Run("1", "2", "--target", "10").Out));

    [Theory]
    [InlineData]
    [InlineData("1", "2")]
    [InlineData("1", "--target", "0")]
    [InlineData("1", "--target", "x")]
    [InlineData("0", "--target", "5")]
    [InlineData("a", "--target", "5")]
    [InlineData("1", "--target", "5", "--limit", "0")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
