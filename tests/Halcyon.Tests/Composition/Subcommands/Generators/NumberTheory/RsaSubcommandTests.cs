using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class RsaSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new RsaSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItShowsTheKeysAndEncrypts() =>
        Assert.Equal(
            ["p 61, q 53", "modulus n 3233, totient 3120", "public key (e, n) = (17, 3233)", "private key (d, n) = (2753, 3233)", "65 encrypts to 2790"],
            Lines(Run("61", "53", "--exponent", "17", "--encrypt", "65").Out));

    [Fact]
    public void ItDecrypts() => Assert.Contains("2790 decrypts to 65", Run("61", "53", "--exponent", "17", "--decrypt", "2790").Out);

    [Fact]
    public void KeysAloneAreShownWithoutAMessage() => Assert.Equal(4, Lines(Run("61", "53").Out).Length);

    [Theory]
    [InlineData]
    [InlineData("61")]
    [InlineData("61", "53", "9")]
    [InlineData("60", "53")]
    [InlineData("61", "61")]
    [InlineData("61", "53", "--exponent", "4")]
    [InlineData("61", "53", "--exponent", "x")]
    [InlineData("61", "53", "--encrypt", "3233")]
    [InlineData("61", "53", "--encrypt", "x")]
    [InlineData("61", "53", "--encrypt", "1", "--decrypt", "1")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
