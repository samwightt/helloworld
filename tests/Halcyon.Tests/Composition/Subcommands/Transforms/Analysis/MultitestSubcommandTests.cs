using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class MultitestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new MultitestSubcommand(), args, input);

    [Fact]
    public void ItListsAdjustedValuesAndASummary()
    {
        var (code, output, _) = Run("0.01 0.04 0.03 0.005");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("0.03", output);
        Assert.Contains("significant", output);
        Assert.Contains("2 of 4 significant at 0.05 after correction (4 before)", output);
    }

    [Fact]
    public void BonferroniIsStricter() => Assert.Contains("2 of 4 significant", Run("0.01 0.04 0.03 0.005", "--method", "bonferroni").Out);

    [Fact]
    public void BhFindsMore() => Assert.Contains("4 of 4 significant", Run("0.01 0.04 0.03 0.005", "--method", "bh").Out);

    [Fact]
    public void AlphaChangesTheVerdict() => Assert.Contains("0 of 4 significant at 0.001", Run("0.01 0.04 0.03 0.005", "--alpha", "0.001").Out);

    [Theory]
    [InlineData("")]
    [InlineData("0.5 1.5")]
    [InlineData("a")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Theory]
    [InlineData("--method", "x")]
    [InlineData("--alpha", "0.9")]
    public void BadOptionsExitTwo(string option, string value) => Assert.Equal(ExitCode.Of(2), Run("0.5", option, value).Code);
}
