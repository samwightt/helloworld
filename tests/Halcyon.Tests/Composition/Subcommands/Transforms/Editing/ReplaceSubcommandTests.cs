using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Editing;

public class ReplaceSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "Ada 1815\nGrace 1906\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new ReplaceSubcommand(), args, input, files);

    [Fact]
    public void ItReplacesMatchesInStandardInput()
    {
        var (code, output, _) = Run(["--find", @"(\w+) (\d+)", "--with", "$2: $1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1815: Ada\n1906: Grace\n", output);
    }

    [Fact]
    public void ItReadsAFileAndIgnoresCaseWhenAsked() =>
        Assert.Equal("X 1\n", Run(["f", "--find", "ada", "--with", "X", "--ignore-case"], files: new() { ["f"] = "Ada 1\n" }).Out);

    [Fact]
    public void OnlyMatchingListsTheMatches() =>
        Assert.Equal("1815\n1906\n", Run(["--find", @"\d+", "--only-matching"]).Out);

    [Fact]
    public void OnlyMatchingWithAReplacementRewritesEachMatch() =>
        Assert.Equal("<1815>\n<1906>\n", Run(["--find", @"\d+", "--only-matching", "--with", "<$&>"]).Out);

    [Fact]
    public void CountCountsTheMatches() => Assert.Equal("2\n", Run(["--find", @"\d+", "--count"]).Out);

    [Theory]
    [InlineData("--with x")]
    [InlineData("--find a")]
    [InlineData("--find a --with x extra more")]
    [InlineData("--find ( --with x")]
    [InlineData("--find a --count --with x")]
    [InlineData("--find a --count --only-matching")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon replace", error);
    }

    [Fact]
    public void ARunawayPatternFails()
    {
        var (code, _, error) = Run(["--find", "(a+)+$", "--count"], new string('a', 60) + "!");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("took too long", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope", "--find", "a", "--count"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon replace: cannot read 'nope'", error);
    }
}
