using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class CrtSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CrtSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItSolvesTheClassicSystem() =>
        Assert.Equal(
            ["x ≡ 2 (mod 3)", "x ≡ 3 (mod 5)", "x ≡ 2 (mod 7)", "x ≡ 23 (mod 105)", "smallest solution 23, then every 105 more"],
            Lines(Run("2:3", "3:5", "2:7").Out));

    [Fact]
    public void ItSaysWhenThereIsNoSolution() => Assert.Contains("no solution", Run("1:2", "0:4").Out);

    [Fact]
    public void LargeRemaindersAreReducedFirst() => Assert.Contains("x ≡ 2 (mod 5)", Run("12:5").Out);

    [Theory]
    [InlineData]
    [InlineData("3")]
    [InlineData("1:0")]
    [InlineData("a:b")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void TooManyCongruencesAreAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(Enumerable.Repeat("1:2", 21).ToArray()).Code);
}
