using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Layout;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Layout;

public class TreeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "a\n  b\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new TreeSubcommand(), args, input, files);

    [Fact]
    public void ItDrawsAnOutlineFromStandardInput()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("a\n└── b\n", output);
    }

    [Fact]
    public void AsciiUsesPlainCharacters() => Assert.Equal("a\n`-- b\n", Run(["--ascii"]).Out);

    [Fact]
    public void PathsReadsPathLists() => Assert.Equal("x\n`-- y\n", Run(["--paths", "--ascii"], "x/y\n").Out);

    [Fact]
    public void ItReadsAFile() => Assert.Equal("f\n", Run(["t"], files: new() { ["t"] = "f" }).Out);

    [Theory]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon tree", error);
    }

    [Fact]
    public void EmptyInputFails()
    {
        var (code, _, error) = Run([], "\n");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon tree: There is nothing to draw.", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon tree: cannot read 'nope'", error);
    }
}
