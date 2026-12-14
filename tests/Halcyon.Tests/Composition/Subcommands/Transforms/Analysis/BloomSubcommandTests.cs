using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class BloomSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new BloomSubcommand(), args, input);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItReportsTheFilterAndDrawsItsBits()
    {
        var lines = Lines(Run(["--bits", "64"], "the quick brown fox jumps over the lazy dog").Out);
        Assert.Equal("8 distinct words in 64 bits with 3 hashes", lines[0]);
        Assert.Equal(64, lines[1].Length);
        Assert.Matches("^[.#]+$", lines[1]);
        Assert.Contains("of 64 bits set", lines[2]);
        Assert.StartsWith("chance a word never added looks present:", lines[3]);
    }

    [Fact]
    public void AddedWordsAreProbablyPresentIgnoringCase() =>
        Assert.Contains("FOX: probably present", Run(["--query", "FOX"], "the quick brown fox").Out);

    [Fact]
    public void AbsentWordsAreDefinitelyAbsentInASparseFilter() =>
        Assert.Contains("cat: definitely absent", Run(["--bits", "5000", "--query", "cat"], "the quick brown fox").Out);

    [Fact]
    public void LongFiltersWrapAtSixtyFourBits() => Assert.Equal([64, 64, 22], Lines(Run(["--bits", "150"], "word").Out).Skip(1).Take(3).Select(row => row.Length));

    [Fact]
    public void RepeatedWordsCountOnce() => Assert.StartsWith("1 distinct word in", Run([], "echo Echo ECHO").Out);

    [Theory]
    [InlineData("--bits", "0")]
    [InlineData("--bits", "100001")]
    [InlineData("--hashes", "0")]
    [InlineData("--hashes", "33")]
    public void BadOptionsAreUsageErrors(string option, string value) => Assert.Equal(SubcommandCatalog.UsageError, Run([option, value], "word").Code);
}
