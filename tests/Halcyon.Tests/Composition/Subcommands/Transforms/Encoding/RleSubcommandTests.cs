using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class RleSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "aaabcc", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new RleSubcommand(), args, input, files);

    [Fact]
    public void ItEncodes()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("3ab2c", output.Trim());
    }

    [Fact]
    public void ItEncodesLineBreaksOnOneLine() => Assert.Equal("a\\nb", Run([], "a\nb").Out.Trim());

    [Fact]
    public void ItDecodesWithoutAddingALineBreak() => Assert.Equal("aaabcc", Run(["--decode"], "3ab2c\n").Out);

    [Fact]
    public void ItReadsAFile() => Assert.Equal("4x", Run(["in.txt"], "", new() { ["in.txt"] = "xxxx" }).Out.Trim());

    [Theory]
    [InlineData("3")]
    [InlineData("0a")]
    [InlineData("\\q")]
    public void ItRefusesInputThatCannotBeDecoded(string encoded)
    {
        var (code, _, error) = Run(["--decode"], encoded);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon rle", error);
    }

    [Fact]
    public void ItRefusesUnknownOptions()
    {
        var (code, _, error) = Run(["--bogus"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon rle", error);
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
