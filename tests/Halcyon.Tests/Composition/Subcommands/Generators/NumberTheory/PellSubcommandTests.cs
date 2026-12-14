using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class PellSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new PellSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItSolvesTheFamousHardCase() => Assert.Equal(["x² − 61y² = 1: x = 1766319049, y = 226153980"], Lines(Run("61").Out));

    [Fact]
    public void CountListsSeveralSolutions() =>
        Assert.Equal(["x² − 2y² = 1: x = 3, y = 2", "x² − 2y² = 1: x = 17, y = 12", "x² − 2y² = 1: x = 99, y = 70"], Lines(Run("2", "--count", "3").Out));

    [Fact]
    public void SeveralNumbersAreEachSolved() => Assert.Equal(2, Lines(Run("2", "3").Out).Length);

    [Theory]
    [InlineData]
    [InlineData("1")]
    [InlineData("9")]
    [InlineData("x")]
    [InlineData("1000001")]
    [InlineData("2", "--count", "0")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
