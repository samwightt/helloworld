using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class HuffmanSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "aaaabbc\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new HuffmanSubcommand(), args, input, files);

    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItPrintsTheTableAndTheSavings()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        var lines = Lines(output);
        Assert.StartsWith("a ", lines[0]);
        Assert.Equal(4, lines.Length);
        Assert.Equal("56 bits as UTF-8 -> 10 bits (17.9%); entropy limit 9.7 bits", lines[^1]);
    }

    [Fact]
    public void BitsAddsTheEncodedText()
    {
        var lines = Lines(Run(["--bits"]).Out);

        Assert.Equal(5, lines.Length);
        Assert.Equal(10, lines[^1].Length);
        Assert.Matches("^[01]+$", lines[^1]);
    }

    [Fact]
    public void ItNamesWhitespaceCharacters()
    {
        var output = Run([], "a b\tc").Out;

        Assert.Contains("' '", output);
        Assert.Contains("\\t", output);
    }

    [Fact]
    public void ItReadsAFile() => Assert.StartsWith("x ", Run(["f.txt"], "", new() { ["f.txt"] = "xxxxy" }).Out);

    [Fact]
    public void EmptyInputFails()
    {
        var (code, _, error) = Run([], "\n");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("no text", error);
    }

    [Fact]
    public void ItRefusesAnUnknownOption()
    {
        var (code, _, error) = Run(["--tree"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon huffman", error);
    }
}
