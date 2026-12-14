using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class GrepSubcommandTests
{
    private const string Text = "apple pie\nBanana split\ncherry tart\napple crumble\ndate loaf\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new GrepSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItKeepsMatchingLines()
    {
        var (code, output, _) = Run(["apple"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["apple pie", "apple crumble"], Rows(output));
    }

    [Fact]
    public void ItIsCaseSensitiveUnlessAsked()
    {
        Assert.Empty(Rows(Run(["banana"]).Out));
        Assert.Equal(["Banana split"], Rows(Run(["banana", "--ignore-case"]).Out));
    }

    [Fact]
    public void ItInverts() => Assert.Equal(["Banana split", "cherry tart", "date loaf"], Rows(Run(["apple", "--invert"]).Out));

    [Fact]
    public void ItNumbersLines() => Assert.Equal(["1:apple pie", "4:apple crumble"], Rows(Run(["apple", "--number"]).Out));

    [Fact]
    public void ItAddsContextWithSeparators() =>
        Assert.Equal(["apple pie", "Banana split", "--", "apple crumble", "date loaf"], Rows(Run(["pie|date", "--context", "1"]).Out));

    [Fact]
    public void ItCounts() => Assert.Equal("2", Run(["apple", "--count"]).Out.Trim());

    [Fact]
    public void FindingNothingIsNotAnErrorAndCountsZero()
    {
        Assert.Equal(ExitCode.Success, Run(["zzz"]).Code);
        Assert.Equal("0", Run(["zzz", "--count"]).Out.Trim());
    }

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["tart"], Rows(Run(["tart", "menu.txt"], "", new() { ["menu.txt"] = "tart\n" }).Out));

    [Fact]
    public void ItRefusesAnInvalidExpression()
    {
        var (code, _, error) = Run(["("]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon grep", error);
    }

    [Theory]
    [InlineData("--context", "-1")]
    [InlineData("--context", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run(["a", option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon grep", error);
    }

    [Fact]
    public void ItNeedsAnExpressionAndAtMostOneFile()
    {
        Assert.Equal(SubcommandCatalog.UsageError, Run([]).Code);
        Assert.Equal(SubcommandCatalog.UsageError, Run(["a", "b", "c"]).Code);
    }

    [Fact]
    public void ItReportsAnUnreadableFile()
    {
        var (code, _, error) = Run(["a", "missing.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'missing.txt'", error);
    }
}
