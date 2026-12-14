using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class TypoSubcommandTests
{
    private const string Text = "the quick brown fox jumps over the lazy dog\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Text, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new TypoSubcommand(), args, input, files);

    [Fact]
    public void ItSpoilsTheText()
    {
        var (code, output, _) = Run(["--rate", "100", "--seed", "1"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.NotEqual(Text, output);
    }

    [Fact]
    public void AZeroRateLeavesTheTextAlone() => Assert.Equal(Text, Run(["--rate", "0"]).Out);

    [Fact]
    public void ASeedMakesItRepeatable() =>
        Assert.Equal(Run(["--rate", "40", "--seed", "5"]).Out, Run(["--rate", "40", "--seed", "5"]).Out);

    [Fact]
    public void ItReadsAFile() =>
        Assert.Equal("abc", Run(["--rate", "0", "in.txt"], "", new() { ["in.txt"] = "abc" }).Out);

    [Theory]
    [InlineData("--rate", "101")]
    [InlineData("--rate", "-1")]
    [InlineData("--rate", "lots")]
    [InlineData("--seed", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon typo", error);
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
