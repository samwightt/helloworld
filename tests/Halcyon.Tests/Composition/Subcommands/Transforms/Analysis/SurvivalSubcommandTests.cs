using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class SurvivalSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new SurvivalSubcommand(), args, input);

    [Fact]
    public void ItPrintsTheCurveAndTheMedian()
    {
        var (code, output, _) = Run("1\n2\n3\n4");
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("time  at risk  events  survival  95% interval", lines[0]);
        Assert.StartsWith("   1        4       1     0.750", lines[1]);
        Assert.Equal("median survival: 2", lines[^1]);
    }

    [Fact]
    public void AMedianThatIsNeverReachedSaysSo() => Assert.EndsWith("median survival: not reached" + Environment.NewLine, Run("1\n5 0\n6 0\n7 0").Out);

    [Fact]
    public void ChartAddsABarPerStep() => Assert.Contains("t=3", Run("1\n2\n3\n4", "--chart").Out);

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1 0\n2 0")]
    public void BadInputExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
