using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class ColumnsSubcommandTests
{
    private const string Text = "aaa bbb ccc ddd eee fff";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new ColumnsSubcommand(), args, input, files);

    [Fact]
    public void ItSetsStandardInputInTwoColumnsByDefault()
    {
        var (code, output, _) = Run(["--width", "8"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("aaa bbb    eee fff\nccc ddd\n", output);
    }

    [Fact]
    public void ItHonoursColumnsGapAndDivider() =>
        Assert.Equal("aaa bbb  |  eee fff\nccc ddd  |\n", Run(["--columns", "2", "--width", "8", "--gap", "5", "--divider", "|"]).Out);

    [Fact]
    public void ItReadsAFile() => Assert.Equal("x\n", Run(["f", "--columns", "1"], files: new() { ["f"] = "x" }).Out);

    [Theory]
    [InlineData("--columns 0")]
    [InlineData("--columns 13")]
    [InlineData("--width 7")]
    [InlineData("--gap 0")]
    [InlineData("--gap x")]
    [InlineData("--divider ab")]
    [InlineData("--divider  ")]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon columns", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon columns: cannot read 'nope'", error);
    }
}
