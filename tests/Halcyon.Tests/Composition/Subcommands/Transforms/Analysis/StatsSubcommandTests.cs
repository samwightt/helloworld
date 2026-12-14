using System.Text.Json;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class StatsSubcommandTests
{
    private const string Sample = "The cat sat. The cat ran!\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Sample, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new StatsSubcommand(), args, input, files);

    [Fact]
    public void ItReportsTheStatisticsAsText()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("lines:          1\n", output);
        Assert.Contains("words:          6\n", output);
        Assert.Contains("unique words:   4\n", output);
        Assert.Contains("sentences:      2\n", output);
        Assert.Contains("characters:     26\n", output);
        Assert.Contains("average word:   3.0 characters\n", output);
        Assert.Contains("longest word:   The\n", output);
        Assert.Contains("reading time:   0.0 min\n", output);
        Assert.Contains("top words:\n  cat           2\n  the           2\n  ran           1\n", output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Contains("words:          2", Run(["a.txt"], files: new() { ["a.txt"] = "two words" }).Out);

    [Fact]
    public void Top_LimitsTheListAndZeroOmitsIt()
    {
        Assert.Contains("  cat           2\n  the           2\n", Run(["--top", "2"]).Out);
        Assert.DoesNotContain("  ran", Run(["--top", "2"]).Out);
        Assert.DoesNotContain("top words", Run(["--top", "0"]).Out);
    }

    [Fact]
    public void MinLength_SkipsShortWordsInTheTopList() =>
        Assert.DoesNotContain("  the ", Run(["--min-length", "4"]).Out);

    [Fact]
    public void Json_GivesAMachineReadableObject()
    {
        var (_, output, _) = Run(["--format", "json", "--top", "1"]);
        using var document = JsonDocument.Parse(output);
        var root = document.RootElement;

        Assert.Equal(6, root.GetProperty("words").GetInt32());
        Assert.Equal(4, root.GetProperty("uniqueWords").GetInt32());
        Assert.Equal("The", root.GetProperty("longestWord").GetString());
        Assert.Equal("cat", root.GetProperty("topWords")[0].GetProperty("word").GetString());
        Assert.Equal(2, root.GetProperty("topWords")[0].GetProperty("count").GetInt32());
        Assert.Equal(1, root.GetProperty("topWords").GetArrayLength());
    }

    [Fact]
    public void AMissingFile_Fails()
    {
        var (code, _, error) = Run(["gone.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'gone.txt'", error);
    }

    [Theory]
    [InlineData("a b", "Unexpected argument 'b'.")]
    [InlineData("--format xml", "Unknown format 'xml'. Choose one of: text, json.")]
    [InlineData("--top -1", "--top must be between 0 and 1000.")]
    [InlineData("--min-length 0", "--min-length must be between 1 and 100.")]
    [InlineData("--top x", "--top needs a whole number, not 'x'.")]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced, string problem)
    {
        var (code, output, error) = Run(spaced.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains(problem, error);
        Assert.Contains("Usage: halcyon stats", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new StatsSubcommand();

        Assert.Equal("stats", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
