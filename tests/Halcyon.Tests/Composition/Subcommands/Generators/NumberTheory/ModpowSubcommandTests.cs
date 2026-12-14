using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class ModpowSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new ModpowSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItComputesThePower() => Assert.Equal(["4^13 mod 497 = 445"], Lines(Run("4", "13", "497").Out));

    [Fact]
    public void StepsShowTheWorking() =>
        Assert.Equal(
            ["exponent in binary: 1101", "bit 1: square -> 1, multiply by 4 -> 4", "bit 1: square -> 16, multiply by 4 -> 64", "bit 0: square -> 120", "bit 1: square -> 484, multiply by 4 -> 445", "4^13 mod 497 = 445"],
            Lines(Run("4", "13", "497", "--steps").Out));

    [Fact]
    public void ZeroExponentWithStepsShowsZeroBinary() => Assert.Contains("exponent in binary: 0", Run("2", "0", "5", "--steps").Out);

    [Fact]
    public void HugeNumbersWork() => Assert.Contains("= 136318165", Run("3", "200", "1000000007").Out);

    [Theory]
    [InlineData]
    [InlineData("1", "2")]
    [InlineData("1", "2", "3", "4")]
    [InlineData("1", "2", "0")]
    [InlineData("a", "2", "3")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void ATooLongExponentIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run("2", new string('9', 1300), "5").Code);
}
