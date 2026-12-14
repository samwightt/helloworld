using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class GcdSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new GcdSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItReportsGcdAndLcmOfManyNumbers() => Assert.Equal(["gcd 6", "lcm 180"], Lines(Run("12", "18", "30").Out));

    [Fact]
    public void StepsShowTheAlgorithmAndBezoutsIdentity() =>
        Assert.Equal(
            ["240 = 5 × 46 + 10", "46 = 4 × 10 + 6", "10 = 1 × 6 + 4", "6 = 1 × 4 + 2", "4 = 2 × 2 + 0", "gcd 2", "lcm 5520", "240 × (-9) + 46 × 47 = 2"],
            Lines(Run("240", "46", "--steps").Out));

    [Fact]
    public void BigNumbersAreAccepted() => Assert.Contains("gcd 1", Run("100000000000000000000", "3").Out);

    [Theory]
    [InlineData]
    [InlineData("5")]
    [InlineData("5", "0")]
    [InlineData("5", "x")]
    [InlineData("5", "-3")]
    [InlineData("4", "6", "8", "--steps")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
