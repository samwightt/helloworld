using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class FrameSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "hi\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new FrameSubcommand(), args, input, files);

    [Fact]
    public void ItDrawsASingleLineFrameByDefault()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["┌────┐", "│ hi │", "└────┘"], output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')));
    }

    [Fact]
    public void ItAppliesStylePaddingAndTitle()
    {
        var lines = Run(["--style", "ASCII", "--padding", "0", "--title", "T"], "hi    \n").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["+- T --+", "|hi    |", "+------+"], lines.Select(line => line.TrimEnd('\r')));
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Contains("│ x │", Run(["a.txt"], "", new() { ["a.txt"] = "x" }).Out);

    [Theory]
    [InlineData("--style", "wavy")]
    [InlineData("--padding", "-1")]
    [InlineData("--padding", "99")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon frame", error);
    }

    [Fact]
    public void ItRefusesExtraArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run(["a", "b"]).Code);

    [Fact]
    public void ItReportsAnUnreadableFile()
    {
        var (code, _, error) = Run(["missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'missing.txt'", error);
    }
}
