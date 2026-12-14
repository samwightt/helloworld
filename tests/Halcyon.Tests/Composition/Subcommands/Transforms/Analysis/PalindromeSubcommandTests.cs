using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class PalindromeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "Was it a car or a cat I saw? Racecar.\n", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new PalindromeSubcommand(), args, input, files);

    [Fact]
    public void ItListsTheLongestPalindromesFirst()
    {
        var (code, output, _) = Run(["--min", "7"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("19 Was it a car or a cat I saw\n7 Racecar\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void TopLimitsTheList() => Assert.Single(Run(["--min", "3", "--top", "1"]).Out.Split('\n', StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void ItReadsAFile() =>
        Assert.Contains("5 level", Run(["notes.txt"], files: new() { ["notes.txt"] = "a level b" }).Out);

    [Fact]
    public void LineBreaksInsideAPassageAreShownAsSpaces() =>
        Assert.Equal("4 ab ba" + Environment.NewLine, Run(["--min", "4"], "ab\nba").Out);

    [Fact]
    public void NothingFoundExitsWithFailure() => Assert.Equal(ExitCode.Failure, Run(["--min", "50"]).Code);

    [Theory]
    [InlineData("--min", "0")]
    [InlineData("--top", "x")]
    [InlineData("a", "b")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
