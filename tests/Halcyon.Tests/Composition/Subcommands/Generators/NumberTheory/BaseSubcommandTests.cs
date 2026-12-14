using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class BaseSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BaseSubcommand(), args);

    [Fact]
    public void ItShowsTheCommonBases() =>
        Assert.Equal("binary 11111111  octal 377  decimal 255  hex ff" + Environment.NewLine, Run("255").Out);

    [Fact]
    public void PrefixesChooseTheInputBase() => Assert.Equal("255" + Environment.NewLine, Run("0xff", "--to", "10").Out);

    [Fact]
    public void FromReadsInThatBase() => Assert.Equal("1295" + Environment.NewLine, Run("zz", "--from", "36", "--to", "10").Out);

    [Fact]
    public void SeveralNumbersGetALineEach() => Assert.Equal(["1", "10", "11"], Run("1", "2", "3", "--to", "2").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void BitsAreDrawnUnderTheConversion()
    {
        var lines = Run("5", "--to", "16", "--bits").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["5", "7654 3210", "0000 0101"], lines);
    }

    [Fact]
    public void DoubleDashLetsANegativeNumberThrough() =>
        Assert.Equal("binary -101  octal -5  decimal -5  hex -5" + Environment.NewLine, Run("--", "-5").Out);

    [Theory]
    [InlineData]
    [InlineData("12", "--from", "2")]
    [InlineData("abc")]
    [InlineData("1", "--to", "1")]
    [InlineData("1", "--from", "40")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
