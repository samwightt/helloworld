using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class ScrambleSubcommandTests
{
    private const string Text = "reading scrambled sentences remains easy\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new ScrambleSubcommand(), args, input, files);

    [Fact]
    public void ItScramblesTheInnerLettersByDefault()
    {
        var (code, output, _) = Run(["--seed", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(Text.Length, output.Length);
        Assert.NotEqual(Text, output);
        Assert.StartsWith("r", output);
        Assert.EndsWith("y\n", output);
    }

    [Theory]
    [InlineData("inner")]
    [InlineData("letters")]
    [InlineData("WORDS")]
    public void ItAcceptsEveryMode(string mode) => Assert.Equal(ExitCode.Success, Run(["--mode", mode, "--seed", "2"]).Code);

    [Fact]
    public void WordsModeKeepsTheWords() =>
        Assert.Equal(Text.Split(' ', '\n').Order(), Run(["--mode", "words", "--seed", "1"]).Out.Split(' ', '\n').Order());

    [Fact]
    public void ItIsReproducibleWithASeedAndReadsAFile()
    {
        var files = new Dictionary<string, string> { ["f"] = Text };

        Assert.Equal(Run(["f", "--seed", "5"], files: files).Out, Run(["--seed", "5"]).Out);
    }

    [Theory]
    [InlineData("--mode sideways")]
    [InlineData("--seed x")]
    [InlineData("a b")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' '));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon scramble", error);
    }

    [Fact]
    public void AMissingFileFails()
    {
        var (code, _, error) = Run(["nope"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon scramble: cannot read 'nope'", error);
    }
}
