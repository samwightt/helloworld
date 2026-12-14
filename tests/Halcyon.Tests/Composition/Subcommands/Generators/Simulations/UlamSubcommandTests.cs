using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class UlamSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new UlamSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItDrawsTheSpiral() =>
        Assert.Equal(
            [". . . . # . # . .", ". # . . . . . # .", "# . # . . . # . .", ". . . # . # . # .", ". . # . . # # . #", ". # . # . . . . .", "# . . . # . . . .", ". # . . . # . . .", "# . . . . . # . ."],
            Lines(Run("--size", "9").Out));

    [Fact]
    public void TheDefaultSizeIs31() => Assert.Equal(31, Lines(Run().Out).Length);

    [Fact]
    public void AStartOtherThanOneChangesThePicture() => Assert.NotEqual(Run("--size", "9").Out, Run("--size", "9", "--start", "41").Out);

    [Theory]
    [InlineData("--size", "2")]
    [InlineData("--size", "100")]
    [InlineData("--size", "x")]
    [InlineData("--start", "0")]
    [InlineData("--start", "x")]
    [InlineData("--start", "9999999999999999999")]
    [InlineData("extra")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
