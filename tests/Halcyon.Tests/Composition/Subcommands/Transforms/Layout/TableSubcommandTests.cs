using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class TableSubcommandTests
{
    private const string Csv = "name,qty\napple,3\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Csv, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new TableSubcommand(), args, input, files);

    [Fact]
    public void ItRendersStandardInputAsAPlainTable()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("name   qty\n-----  ---\napple  3\n", output);
    }

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal("a\n-\n1\n", Run(["t.csv"], files: new() { ["t.csv"] = "a\n1" }).Out);

    [Fact]
    public void ItRendersMarkdownAndBoxStyles()
    {
        Assert.StartsWith("| name  | qty |", Run(["--style", "markdown"]).Out);
        Assert.StartsWith("+-------+-----+", Run(["--style", "box"]).Out);
    }

    [Fact]
    public void ItAlignsCells() => Assert.Contains("apple    3", Run(["--align", "right"]).Out);

    [Fact]
    public void NoHeaderDropsTheRule() => Assert.Equal("name   qty\napple  3\n", Run(["--no-header"]).Out);

    [Theory]
    [InlineData("tab")]
    [InlineData("TAB")]
    public void ItReadsTabSeparatedText(string delimiter) =>
        Assert.Equal("a  b\n-  -\n1  2\n", Run(["--delimiter", delimiter], "a\tb\n1\t2\n").Out);

    [Fact]
    public void ItReadsACustomDelimiter() => Assert.Equal("a  b\n-  -\n1  2\n", Run(["--delimiter", ";"], "a;b\n1;2\n").Out);

    [Theory]
    [InlineData("--delimiter ab")]
    [InlineData("--delimiter \"")]
    [InlineData("--style fancy")]
    [InlineData("--align up")]
    [InlineData("--bogus")]
    [InlineData("a b")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon table", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope.csv"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon table: cannot read 'nope.csv'", error);
    }

    [Fact]
    public void MalformedCsvFails()
    {
        var (code, _, error) = Run([], "\"open");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("never closed", error);
    }
}
