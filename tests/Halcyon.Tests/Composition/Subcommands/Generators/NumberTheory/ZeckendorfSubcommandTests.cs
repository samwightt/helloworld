using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class ZeckendorfSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new ZeckendorfSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void NumbersAreWrittenAsFibonacciSums() => Assert.Equal(["100 = 89 + 8 + 3", "1 = 1", "17 = 13 + 3 + 1"], Lines(Run("100", "1", "17").Out));

    [Fact]
    public void CodeShowsTheDigits() => Assert.Equal(["100: 1000010100", "4: 101"], Lines(Run("100", "4", "--code").Out));

    [Theory]
    [InlineData]
    [InlineData("0")]
    [InlineData("x")]
    [InlineData("-3")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void TooLongANumberIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(new string('9', 301)).Code);
}
