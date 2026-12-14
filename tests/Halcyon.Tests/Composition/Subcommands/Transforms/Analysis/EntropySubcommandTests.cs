using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class EntropySubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new EntropySubcommand(), args, input);

    [Fact]
    public void ItReportsEachOrderUpToTheRequestedOne()
    {
        var (code, output, _) = Run("abababab", "--order", "1");

        Assert.Equal(ExitCode.Success, code);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(["8 symbols, 2 different; at most 1 bits each", "order 0: 1 bits per symbol (0% below the maximum)", "order 1: 0 bits per symbol (100% below the maximum)"], lines);
    }

    [Fact]
    public void ItDefaultsToOrderTwo() => Assert.Equal(4, Run("abababab").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);

    [Fact]
    public void ItCanMeasureLettersAndWords()
    {
        Assert.Contains("4 symbols, 2 different", Run("Aa, b! B.", "--by", "letters").Out);
        Assert.Contains("6 symbols, 3 different", Run("The cat. the DOG, the cat!", "--by", "words").Out);
    }

    [Theory]
    [InlineData("a", new string[0])]
    [InlineData("", new string[0])]
    [InlineData("abc", new[] { "--order", "5" })]
    [InlineData("abc", new[] { "--by", "bytes" })]
    public void BadInputIsRefused(string input, string[] args) => Assert.Equal(ExitCode.Of(2), Run(input, args).Code);
}
