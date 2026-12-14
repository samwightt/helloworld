using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class CorrelateSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new CorrelateSubcommand(), args, input);

    [Fact]
    public void ItReportsBothCoefficients()
    {
        var (code, output, _) = Run("1 2\n2 1\n3 4\n4 3\n5 5");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("Pearson  r =  0.800  p = 0.1", lines[0]);
        Assert.EndsWith("(very strong positive)", lines[0]);
        Assert.StartsWith("Spearman r =  0.800", lines[1]);
        Assert.StartsWith("Pearson 95% interval: ", lines[2]);
        Assert.Equal("5 pairs", lines[3]);
    }

    [Fact]
    public void APerfectLineHasNoInterval() => Assert.DoesNotContain("interval", Run("1 2\n2 4\n3 6").Out);

    [Theory]
    [InlineData("1 2\n2 3")]
    [InlineData("1 2\n1 3\n1 4")]
    [InlineData("a b\nc d\ne f")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
