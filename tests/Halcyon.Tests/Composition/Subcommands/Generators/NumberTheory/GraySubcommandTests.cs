using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class GraySubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new GraySubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void NumbersAreEncoded() => Assert.Equal(["5: binary 101 → gray 111 (7)", "0: binary 0 → gray 0 (0)"], Lines(Run("5", "0").Out));

    [Fact]
    public void DecodeGoesTheOtherWay() => Assert.Equal(["7: gray 111 → binary 101 (5)"], Lines(Run("7", "--decode").Out));

    [Fact]
    public void TableListsEveryCode() =>
        Assert.Equal(["0  000  000", "1  001  001", "2  010  011", "3  011  010", "4  100  110", "5  101  111", "6  110  101", "7  111  100"], Lines(Run("3", "--table").Out));

    [Fact]
    public void HugeNumbersAreAccepted() => Assert.Contains("→ gray", Run("123456789012345678901234567890").Out);

    [Theory]
    [InlineData]
    [InlineData("x")]
    [InlineData("-1")]
    [InlineData("5", "--decode", "--table")]
    [InlineData("0", "--table")]
    [InlineData("13", "--table")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
