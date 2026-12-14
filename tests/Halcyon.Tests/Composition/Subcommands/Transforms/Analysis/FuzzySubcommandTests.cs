using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class FuzzySubcommandTests
{
    private const string Words = "kitten\nsitting\nmitten\nbitten\nzebra\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new FuzzySubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItListsTheNearestLinesFirst()
    {
        var (code, output, _) = Run(["--to", "kitten"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["kitten", "mitten", "bitten", "sitting"], Rows(output));
    }

    [Fact]
    public void ScoresShowTheDistance() =>
        Assert.Equal(["0 kitten", "1 mitten"], Rows(Run(["--to", "kitten", "--scores", "--top", "2"]).Out));

    [Fact]
    public void WithinNarrowsTheMatches() =>
        Assert.Equal(["kitten"], Rows(Run(["--to", "kitten", "--within", "0"]).Out));

    [Fact]
    public void IgnoreCaseComparesLettersLoosely()
    {
        Assert.Equal(ExitCode.Failure, Run(["--to", "ZEBRA", "--within", "0"]).Code);
        Assert.Equal(["zebra"], Rows(Run(["--to", "ZEBRA", "--within", "0", "--ignore-case"]).Out));
    }

    [Fact]
    public void NothingCloseExitsWithFailure()
    {
        var (code, output, _) = Run(["--to", "qqqqqqqq"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("", output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal(["cat"], Rows(Run(["--to", "cat", "words.txt", "--within", "0"], "", new() { ["words.txt"] = "cat\ndog\n" }).Out));

    [Theory]
    [InlineData("--top", "0")]
    [InlineData("--within", "x")]
    public void ItRefusesBadNumbers(string option, string value)
    {
        var (code, _, error) = Run(["--to", "a", option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon fuzzy", error);
    }

    [Fact]
    public void ItNeedsAQuery()
    {
        var (code, _, error) = Run([]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("--to", error);
    }
}
