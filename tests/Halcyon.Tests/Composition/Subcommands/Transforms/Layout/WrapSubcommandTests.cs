using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class WrapSubcommandTests
{
    private const string Text = "the quick brown fox jumps over the lazy dog\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new WrapSubcommand(), args, input, files);

    [Fact]
    public void ItWrapsStandardInputToTheWidth()
    {
        var (code, output, _) = Run(["--width", "15"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["the quick brown", "fox jumps over", "the lazy dog"], output.Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void ItWrapsAtSeventyTwoColumnsByDefault() =>
        Assert.Equal(Text, Run([]).Out.Replace("\r\n", "\n"));

    [Fact]
    public void ItReadsAFile() =>
        Assert.Contains("fox", Run(["notes.txt", "--width", "5"], "", new() { ["notes.txt"] = Text }).Out);

    [Theory]
    [InlineData("left")]
    [InlineData("RIGHT")]
    [InlineData("center")]
    [InlineData("justify")]
    public void ItAcceptsEveryAlignment(string alignment) => Assert.Equal(ExitCode.Success, Run(["--align", alignment, "--width", "20"]).Code);

    [Fact]
    public void ItAlignsRight() =>
        Assert.StartsWith("   the quick brown", Run(["--align", "right", "--width", "18"]).Out);

    [Theory]
    [InlineData("--align", "diagonal")]
    [InlineData("--width", "0")]
    [InlineData("--width", "abc")]
    [InlineData("--width", "5000")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon wrap", error);
    }

    [Fact]
    public void ItRefusesExtraArguments() => Assert.Equal(SubcommandCatalog.UsageError, Run(["a.txt", "b.txt"]).Code);

    [Fact]
    public void ItReportsAnUnreadableFile()
    {
        var (code, _, error) = Run(["missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon wrap: cannot read 'missing.txt'", error);
    }
}
