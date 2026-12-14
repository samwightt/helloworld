using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class PassphraseSubcommandTests
{
    private const string Words = "alpha bravo charlie delta echo foxtrot golf hotel india juliet kilo lima\n";

    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = Words, Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new PassphraseSubcommand(), args, input, files);

    private static string[] Rows(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r')).ToArray();

    [Fact]
    public void ItMakesAFourWordPassphrase()
    {
        var (code, output, _) = Run([]);

        Assert.Equal(ExitCode.Success, code);
        var parts = output.Trim().Split('-');
        Assert.Equal(4, parts.Length);
        Assert.All(parts, part => Assert.Contains(part, Words));
    }

    [Fact]
    public void ItHonoursTheOptions()
    {
        var rows = Rows(Run(["--words", "2", "--count", "3", "--separator", " ", "--capitalize", "--digit"]).Out);

        Assert.Equal(3, rows.Length);
        Assert.All(rows, row => Assert.Matches(@"^[A-Z][a-z]+ [A-Z][a-z]+\d$", row));
    }

    [Fact]
    public void ASeedMakesThemRepeatable() => Assert.Equal(Run(["--seed", "3", "--count", "5"]).Out, Run(["--seed", "3", "--count", "5"]).Out);

    [Fact]
    public void WithoutASeedThePassphrasesVary() => Assert.NotEqual(Run(["--count", "30", "--words", "6"]).Out, Run(["--count", "30", "--words", "6"]).Out);

    [Fact]
    public void ItReportsEntropyOnStandardError()
    {
        var (_, output, error) = Run(["--entropy", "--words", "2"]);

        Assert.DoesNotContain("entropy", output);
        Assert.Contains("about 7.2 bits of entropy per passphrase, from 12 different words", error);
    }

    [Fact]
    public void ItWarnsThatASeedMakesThemGuessable() => Assert.Contains("guessable", Run(["--entropy", "--seed", "1"]).Error);

    [Fact]
    public void LengthLimitsSelectWords() =>
        Assert.All(Rows(Run(["--min-length", "5", "--max-length", "5", "--words", "6"]).Out).Single().Split('-'), word => Assert.Equal(5, word.Length));

    [Fact]
    public void ItReadsAFile() => Assert.Matches(@"^(red|blue)-(red|blue)-(red|blue)-(red|blue)$", Run(["w.txt"], "", new() { ["w.txt"] = "red blue" }).Out.Trim().Replace("-", "-"));

    [Fact]
    public void TooFewWordsFailsWithAMessage()
    {
        var (code, output, error) = Run([], "lonely");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(string.Empty, output);
        Assert.Contains("halcyon passphrase:", error);
    }

    [Theory]
    [InlineData("--words", "0")]
    [InlineData("--words", "21")]
    [InlineData("--count", "101")]
    [InlineData("--min-length", "0")]
    [InlineData("--max-length", "51")]
    [InlineData("--seed", "x")]
    [InlineData("--bogus", "1")]
    public void ItRefusesBadOptions(string option, string value)
    {
        var (code, _, error) = Run([option, value]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon passphrase", error);
    }

    [Fact]
    public void ItRefusesAnInvertedLengthRange() =>
        Assert.Equal(SubcommandCatalog.UsageError, Run(["--min-length", "8", "--max-length", "4"]).Code);
}
