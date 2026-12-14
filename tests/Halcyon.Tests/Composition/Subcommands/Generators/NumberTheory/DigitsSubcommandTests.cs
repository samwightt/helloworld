using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class DigitsSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new DigitsSubcommand(), args);

    [Fact]
    public void ItPrintsGroupedDigits() =>
        Assert.Equal("3.1415926535 8979323846" + Environment.NewLine, Run("pi", "--count", "20").Out);

    [Fact]
    public void GroupZeroPrintsAnUnbrokenRun() =>
        Assert.Equal("2.71828" + Environment.NewLine, Run("e", "--count", "5", "--group", "0").Out);

    [Fact]
    public void FindReportsAPosition() =>
        Assert.Contains("59 first appears at decimal 4.", Run("pi", "--find", "59").Out);

    [Fact]
    public void FindReportsAMissWithinTheCount() =>
        Assert.Contains("00000 does not appear in the first 50 decimals.", Run("pi", "--find", "00000").Out);

    [Theory]
    [InlineData]
    [InlineData("tau")]
    [InlineData("pi", "e")]
    [InlineData("pi", "--count", "0")]
    [InlineData("pi", "--count", "5001")]
    [InlineData("pi", "--group", "101")]
    [InlineData("pi", "--find", "abc")]
    [InlineData("pi", "--find", "")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
