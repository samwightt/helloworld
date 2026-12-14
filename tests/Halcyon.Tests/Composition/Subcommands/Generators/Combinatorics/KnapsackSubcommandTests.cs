using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class KnapsackSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new KnapsackSubcommand(), args);

    [Fact]
    public void ItPicksTheBestItems() =>
        Assert.Equal(
            ["b (weight 3, value 4)", "c (weight 4, value 5)", "total weight 7 of 7, total value 9"],
            Run("a:1:1", "b:3:4", "c:4:5", "d:5:7", "--capacity", "7").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void ItSaysWhenNothingFits() => Assert.Equal("nothing fits in 3" + Environment.NewLine, Run("a:9:1", "--capacity", "3").Out);

    [Theory]
    [InlineData]
    [InlineData("a:1:1")]
    [InlineData("a:1:1", "--capacity", "x")]
    [InlineData("a:1:1", "--capacity", "100001")]
    [InlineData("a:0:1", "--capacity", "5")]
    [InlineData("a", "--capacity", "5")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
