using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Prose;

public class GrammarSubcommandTests
{
    private const string Rules = "top: {a} {b}\na: x\nb: y | z\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Rules, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new GrammarSubcommand(), args, input, files);

    [Fact]
    public void ItGeneratesFromTheFirstRule()
    {
        var (code, output, _) = Run(["-", "--seed", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Matches("^x [yz]\n$", output);
    }

    [Fact]
    public void ItReadsAFileAndStartsWhereAsked() =>
        Assert.Equal("x\n", Run(["g", "--start", "a"], files: new() { ["g"] = Rules }).Out);

    [Fact]
    public void CountWritesSeveralLinesReproducibly()
    {
        var first = Run(["-", "--count", "5", "--seed", "4"]).Out;

        Assert.Equal(5, first.TrimEnd().Split('\n').Length);
        Assert.Equal(first, Run(["-", "--count", "5", "--seed", "4"]).Out);
    }

    [Theory]
    [InlineData("")]
    [InlineData("- extra")]
    [InlineData("- --count 0")]
    [InlineData("- --seed x")]
    [InlineData("- --start nope")]
    [InlineData("- --bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon grammar", error);
    }

    [Fact]
    public void ABadGrammarIsRefusedWithItsLine()
    {
        var (code, _, error) = Run(["-"], "a: {b}");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Line 1: there is no rule named 'b'.", error);
    }

    [Fact]
    public void ARunawayRuleFails()
    {
        var (code, _, error) = Run(["-"], "a: {a}");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("keeps expanding", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon grammar: cannot read 'nope'", error);
    }
}
