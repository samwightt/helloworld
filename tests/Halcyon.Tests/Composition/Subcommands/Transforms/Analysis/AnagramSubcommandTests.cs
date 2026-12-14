using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class AnagramSubcommandTests
{
    private const string Words = "listen\nsilent\nenlist\ncat\nact\nsun\nlit\nsit\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new AnagramSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItGroupsAnagrams()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(["enlist listen silent", "act cat"], Rows(output));
    }

    [Fact]
    public void ItFindsTheWordsThatUseExactlyTheLetters() => Assert.Equal(["enlist", "listen", "silent"], Rows(Run(["--of", "tinsel"]).Out));

    [Fact]
    public void PartialAcceptsWordsMadeFromSomeOfTheLetters() =>
        Assert.Equal(["enlist", "listen", "silent", "lit", "sit"], Rows(Run(["--of", "tinsel", "--partial", "--min-length", "3"]).Out));

    [Fact]
    public void ItReadsAFile() => Assert.Equal(["dog god"], Rows(Run(["w.txt"], "", new() { ["w.txt"] = "dog god" }).Out));

    [Fact]
    public void NothingFoundIsNotAnError()
    {
        var (code, output, _) = Run(["--of", "xyz"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(string.Empty, output);
    }

    [Theory]
    [InlineData("--of", "123")]
    [InlineData("--min-length", "0")]
    [InlineData("--min-length", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon anagram", error);
    }

    [Fact]
    public void PartialNeedsLetters() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--partial"]).Code);
}
