using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class ChartSubcommandTests
{
    private const string Data = "mon 5\ntue 10\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Data, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new ChartSubcommand(), args, input, files);

    [Fact]
    public void ItDrawsBarsFromStandardInput()
    {
        var (code, output, _) = Run(["--width", "10"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("mon | ##### 5\ntue | ########## 10\n", output);
    }

    [Fact]
    public void ItReadsAFileWithTheDefaultWidth() =>
        Assert.Equal(40, Run(["d"], files: new() { ["d"] = "x 1" }).Out.Count(c => c == '#'));

    [Fact]
    public void FillChangesTheBarCharacter() => Assert.Contains("**", Run(["--fill", "*", "--width", "4"]).Out);

    [Fact]
    public void SparkDrawsOneLine() => Assert.Equal("\u2585\u2588\n", Run(["--style", "spark"]).Out);

    [Theory]
    [InlineData("--style pie")]
    [InlineData("--width 0")]
    [InlineData("--width x")]
    [InlineData("--fill ab")]
    [InlineData("--fill  ")]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon chart", error);
    }

    [Fact]
    public void BadDataFailsWithItsLine()
    {
        var (code, _, error) = Run([], "a 1\nb x");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon chart: Line 2: 'x' is not a number.", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon chart: cannot read 'nope'", error);
    }
}
