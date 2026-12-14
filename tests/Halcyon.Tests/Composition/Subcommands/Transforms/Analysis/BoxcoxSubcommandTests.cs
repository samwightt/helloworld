using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class BoxcoxSubcommandTests
{
    private static readonly string Skewed = string.Join(' ', Enumerable.Range(0, 40).Select(i => Math.Exp(i / 8.0).ToString(CultureInfo.InvariantCulture)));

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new BoxcoxSubcommand(), args, input);

    [Fact]
    public void ItReportsTheExponentAndTheImprovement()
    {
        var (code, output, _) = Run(Skewed);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("lambda ", output);
        Assert.Contains("skewness ", output);
        Assert.Contains("->", output);
    }

    [Fact]
    public void ExponentialGrowthNeedsALog() => Assert.Contains("logarithm", Run(Skewed).Out);

    [Fact]
    public void LambdaAndValuesPrintTheTransformedData()
    {
        var (code, output, _) = Run("1 4 9", "--lambda", "0.5", "--values");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["0", "2", "4"], output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Theory]
    [InlineData("1 2 3")]
    [InlineData("1 2 3 4 5 6 7 0")]
    [InlineData("3 3 3 3 3 3 3 3")]
    [InlineData("a b c d e f g h")]
    public void BadDataExitsTwo(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);

    [Fact]
    public void ABadLambdaExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("1 2 3", "--lambda", "9", "--values").Code);
}
