using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Puzzles;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Puzzles;

public class WordsearchSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) =>
        SubcommandTestHost.Run(new WordsearchSubcommand(), args);

    [Fact]
    public void ItPrintsTheGridAndTheWordList()
    {
        var (code, output, _) = Run("cat", "dog", "--seed", "1", "--size", "8");
        var lines = output.Split('\n');

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(8, lines.Take(8).Count(line => line.Length == 15));
        Assert.Equal("", lines[8]);
        Assert.Equal("Words: CAT, DOG", lines[9]);
    }

    [Fact]
    public void ItIsReproducibleWithASeed() => Assert.Equal(Run("a", "--seed", "5").Out, Run("a", "--seed", "5").Out);

    [Fact]
    public void TheGridDefaultsToTenOrBiggerForLongWords()
    {
        Assert.Equal(19, Run("cat", "--seed", "1").Out.Split('\n')[0].Length);
        Assert.Equal(29, Run("abcdefghijklm", "--seed", "1").Out.Split('\n')[0].Length);
    }

    [Fact]
    public void AnswersAddsTheKey() => Assert.Contains(". ", Run("cat", "--seed", "1", "--size", "6", "--answers").Out);

    [Theory]
    [InlineData("")]
    [InlineData("cat --size 2")]
    [InlineData("cat --size x")]
    [InlineData("cat1")]
    [InlineData("elephant --size 5")]
    [InlineData("--bogus")]
    public void BadArgumentsAreRefusedWithUsage(string line)
    {
        var (code, _, error) = Run(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon wordsearch", error);
    }

    [Fact]
    public void ACrowdedGridFails()
    {
        var words = Enumerable.Range(0, 30).Select(n => (char)('a' + (n % 26)) + "bcdefg").ToArray();
        var (code, _, error) = Run([.. words, "--size", "7", "--seed", "1"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("Could not fit", error);
    }
}
