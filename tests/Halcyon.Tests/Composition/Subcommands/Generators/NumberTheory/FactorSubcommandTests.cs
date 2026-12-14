using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class FactorSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new FactorSubcommand(), args);

    [Fact]
    public void ItFactorsEachNumberOnItsOwnLine()
    {
        var (code, output, _) = Run("360", "97");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("360: 2^3 × 3^2 × 5\n97: prime\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void AsciiAvoidsTheMultiplicationSign() => Assert.Equal("12: 2^2 * 3" + Environment.NewLine, Run("12", "--ascii").Out);

    [Fact]
    public void DivisorsAndTotientAreListedOnRequest() =>
        Assert.Equal("12: 2^2 × 3\n  divisors: 1 2 3 4 6 12\n  totient: 4\n".Replace("\n", Environment.NewLine), Run("12", "--divisors", "--totient").Out);

    [Theory]
    [InlineData]
    [InlineData("1")]
    [InlineData("-4")]
    [InlineData("abc")]
    [InlineData("1000000000001")]
    [InlineData("12", "--bogus")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
