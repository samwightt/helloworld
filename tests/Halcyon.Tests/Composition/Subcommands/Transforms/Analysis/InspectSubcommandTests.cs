using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class InspectSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "Aé", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new InspectSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItListsEveryCharacter()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        var rows = Rows(output);
        Assert.Equal(2, rows.Length);
        Assert.StartsWith("U+0041", rows[0]);
        Assert.EndsWith("c3 a9", rows[1]);
    }

    [Fact]
    public void ItShowsTheTrailingNewlineToo() => Assert.Contains("\\n", Run([], "a\n").Out);

    [Fact]
    public void ItStopsAtTheLimitAndSaysHowMuchIsLeft()
    {
        var rows = Rows(Run(["--limit", "2"], "abcde").Out);

        Assert.Equal(3, rows.Length);
        Assert.Contains("3 more characters", rows[2]);
    }

    [Fact]
    public void ItReadsAFile() => Assert.Contains("U+007A", Run(["z.txt"], "", new() { ["z.txt"] = "z" }).Out);

    [Fact]
    public void EmptyInputPrintsNothing() => Assert.Equal(string.Empty, Run([], "").Out);

    [Theory]
    [InlineData("--limit", "0")]
    [InlineData("--limit", "x")]
    [InlineData("--limit", "100001")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon inspect", error);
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
