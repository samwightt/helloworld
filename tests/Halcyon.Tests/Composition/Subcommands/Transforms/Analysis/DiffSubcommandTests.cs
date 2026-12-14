using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class DiffSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new DiffSubcommand(), args, input, files);

    private static Dictionary<string, string> Files(string a, string b) => new() { ["a"] = a, ["b"] = b };

    [Fact]
    public void ItPrintsTheDifferencesAndExitsWithOne()
    {
        var (code, output, _) = Run(["a", "b"], files: Files("x\ny\n", "x\nz\n"));

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("  x\n- y\n+ z\n", output);
    }

    [Fact]
    public void IdenticalTextsExitWithZero()
    {
        var (code, output, _) = Run(["a", "b"], files: Files("x\n", "x\n"));

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("  x\n", output);
    }

    [Fact]
    public void ChangesOnlyHidesSharedLines() =>
        Assert.Equal("- y\n+ z\n", Run(["a", "b", "--changes-only"], files: Files("x\ny\n", "x\nz\n")).Out);

    [Fact]
    public void OneTextMayComeFromStandardInput() =>
        Assert.Equal("+ more\n", Run(["a", "-", "--changes-only"], "one\nmore\n", new() { ["a"] = "one" }).Out);

    [Theory]
    [InlineData("a")]
    [InlineData("a b c")]
    [InlineData("- -")]
    [InlineData("a b --bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '), files: Files("", ""));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon diff", error);
    }

    [Fact]
    public void AMissingFileIsReported()
    {
        var (code, _, error) = Run(["a", "nope"], files: Files("", ""));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("halcyon diff: cannot read 'nope'", error);
    }

    [Fact]
    public void TooLongATextIsRefused()
    {
        var (code, _, error) = Run(["a", "b"], files: Files(string.Join("\n", Enumerable.Repeat("x", 3001)), ""));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("at most 3000 lines", error);
    }
}
