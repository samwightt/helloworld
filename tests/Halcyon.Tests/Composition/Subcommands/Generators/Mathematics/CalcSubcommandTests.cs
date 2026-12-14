using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class CalcSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new CalcSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItEvaluatesAnExpression()
    {
        var (code, output, _) = Run(["--eval", "2 * (3 + 4)"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("14", output.Trim());
    }

    [Fact]
    public void ItEvaluatesEachNonBlankLine() => Assert.Equal(["3", "20", "0.5"], Rows(Run([], "1 + 2\n\n4 * 5\n1 / 2\n").Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["9"], Rows(Run(["sums.txt"], "", new() { ["sums.txt"] = "3 ^ 2" }).Out));

    [Fact]
    public void FloatingPointNoiseIsHidden() => Assert.Equal("0.3", Run(["--eval", "0.1 + 0.2"]).Out.Trim());

    [Fact]
    public void PrecisionFixesTheDecimals()
    {
        Assert.Equal("3.14", Run(["--eval", "pi", "--precision", "2"]).Out.Trim());
        Assert.Equal("3", Run(["--eval", "pi", "--precision", "0"]).Out.Trim());
        Assert.Equal("2.500", Run(["--eval", "5/2", "--precision", "3"]).Out.Trim());
    }

    [Fact]
    public void NegativeZeroIsShownAsZero()
    {
        Assert.Equal("0", Run(["--eval", "-0"]).Out.Trim());
        Assert.Equal("0.00", Run(["--eval", "-0.001", "--precision", "2"]).Out.Trim());
    }

    [Fact]
    public void ABadLineNamesTheLineAndStops()
    {
        var (code, output, error) = Run([], "1 + 1\n2 +\n3 + 3\n");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("2", output.Trim());
        Assert.Contains("halcyon calc: line 2:", error);
    }

    [Fact]
    public void ABadEvalDoesNotMentionALine()
    {
        var (code, _, error) = Run(["--eval", "1 / 0"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.StartsWith("halcyon calc: division by zero", error);
    }

    [Fact]
    public void NothingToCalculateIsRefused() => Assert.Equal(SubcommandCatalog.UsageError, Run([], "\n  \n").Code);

    [Theory]
    [InlineData("--precision", "16")]
    [InlineData("--precision", "-2")]
    [InlineData("--precision", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run(["--eval", "1", option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon calc", error);
    }

    [Fact]
    public void ItRefusesEvalTogetherWithAFile() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--eval", "1", "f.txt"]).Code);

    [Fact]
    public void ItRefusesTwoFiles() => Assert.Equal(SubcommandCatalog.UsageError, Run(["a", "b"]).Code);

    [Fact]
    public void ItReportsAnUnreadableFile()
    {
        var (code, _, error) = Run(["missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'missing.txt'", error);
    }
}
