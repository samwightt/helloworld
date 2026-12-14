using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class TrieSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(string[] args, string input) =>
        SubcommandTestHost.Run(new TrieSubcommand(), args, input);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void ItDrawsTheTree() =>
        Assert.Equal(
            ["3 words in 5 nodes (• marks the end of a word)", "└── c", "    └── a", "        ├── r•", "        │   └── t•", "        └── t•"],
            Lines(Run([], "car cart cat").Out));

    [Fact]
    public void WordsAreLowerCasedAndDeduplicated() => Assert.StartsWith("1 word in 3 nodes", Run([], "Cat cat CAT").Out);

    [Fact]
    public void AsciiUsesPlainCharacters() => Assert.Equal(["2 words in 3 nodes (* marks the end of a word)", "`-- d", "    `-- o*", "        `-- g*"], Lines(Run(["--ascii"], "do dog").Out));

    [Fact]
    public void CompleteListsWordsUnderAPrefix() =>
        Assert.Equal(["3 words start with 'do'", "  do", "  dog", "  dot"], Lines(Run(["--complete", "DO"], "dog dot do cat").Out));

    [Fact]
    public void CompleteHonoursTheLimit() =>
        Assert.Equal(["3 words start with 'ca'", "  car", "  cart", "  … and 1 more"], Lines(Run(["--complete", "ca", "--limit", "2"], "car cart cat").Out));

    [Fact]
    public void NoMatchesIsReportedPlainly() => Assert.Equal(["0 words start with 'z'"], Lines(Run(["--complete", "z"], "car").Out));

    [Fact]
    public void LimitNeedsComplete() => Assert.Equal(SubcommandCatalog.UsageError, Run(["--limit", "5"], "car").Code);

    [Theory]
    [InlineData("")]
    [InlineData("   \n  ")]
    public void NoWordsIsAUsageError(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run([], input).Code);
}
