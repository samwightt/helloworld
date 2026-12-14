using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ChisqSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ChisqSubcommand(), args, input);

    [Fact]
    public void ItTestsATable()
    {
        var (code, output, _) = Run("20 30\n30 20");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("expected counts if rows and columns were independent:", lines[0]);
        Assert.StartsWith("chi-square = 4, df = 1, p = 0.0455", lines[3]);
        Assert.Equal("rows and columns are associated (p < 0.05)", lines[4]);
    }

    [Fact]
    public void ASingleRowIsAGoodnessOfFit()
    {
        var output = Run("18 22 20 20 25 15").Out;

        Assert.Contains("Cohen's w", output);
        Assert.Contains("no significant departure from an even spread", output);
    }

    [Fact]
    public void SmallExpectedCountsWarn() => Assert.Contains("warning: 4 cells expect fewer than 5", Run("1 2\n3 1").Out);

    [Fact]
    public void AStricterAlphaChangesTheVerdict() => Assert.Contains("no significant association (p >= 0.01)", Run("20 30\n30 20", "--alpha", "0.01").Out);

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n3")]
    [InlineData("1 -2\n3 4")]
    [InlineData("0 0\n3 4")]
    [InlineData("7")]
    public void BadTablesExitTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadAlphaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("20 30\n30 20", "--alpha", "0.9").Code);
}
