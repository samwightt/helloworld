using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class RanktestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new RanktestSubcommand(), args, input);

    [Fact]
    public void ItReportsADifference()
    {
        var (code, output, _) = Run("1 2 3 4 5\n6 7 8 9 10");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("medians 3 and 8", output);
        Assert.Contains("U = 0", output);
        Assert.Contains("0% of the time (rank-biserial -1)", output);
        Assert.Contains("the samples differ", output);
    }

    [Fact]
    public void ItReportsNoDifference() => Assert.Contains("no significant difference", Run("1 3 5 7 9\n2 4 6 8 10").Out);

    [Fact]
    public void AlphaChangesTheVerdict() => Assert.Contains("no significant difference", Run("1 2 3 4 5\n6 7 8 9 10", "--alpha", "0.001").Out);

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2\n3 4\n5 6")]
    [InlineData("1\n2 3")]
    [InlineData("2 2\n2 2")]
    [InlineData("a b\nc d")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadAlphaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("1 2\n3 4", "--alpha", "0.9").Code);
}
