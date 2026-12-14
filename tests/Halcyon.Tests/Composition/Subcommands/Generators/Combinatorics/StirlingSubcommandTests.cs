using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class StirlingSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new StirlingSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void SecondKindIsTheDefault() => Assert.Equal(["S(5, k) for k = 0..5: 0 1 15 25 10 1"], Lines(Run("5").Out));

    [Fact]
    public void FirstKindCountsCycles() => Assert.Equal(["c(5, k) for k = 0..5: 0 24 50 35 10 1"], Lines(Run("5", "--kind", "first").Out));

    [Fact]
    public void BellNumbersFollowEachOperand() => Assert.Equal(["B(0) = 1", "B(10) = 115975"], Lines(Run("0", "10", "--kind", "bell").Out));

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("201")]
    [InlineData("-1")]
    [InlineData("5", "--kind", "third")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
