using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class LcsSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new LcsSubcommand(), args);

    [Fact]
    public void ItMarksTheSubsequenceInBothTexts() =>
        Assert.Equal(
            ["GTAB (4 characters)", "AGGTAB", " ^ ^^^", "GXTXAYB", "^ ^ ^ ^"],
            Run("AGGTAB", "GXTXAYB").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void NoOverlapIsSaidPlainly() => Assert.Equal("no common subsequence" + Environment.NewLine, Run("abc", "xyz").Out);

    [Fact]
    public void IgnoreCaseChangesTheResult() => Assert.StartsWith("ABC (3 characters)", Run("ABC", "abc", "--ignore-case").Out);

    [Theory]
    [InlineData]
    [InlineData("one")]
    [InlineData("a", "b", "c")]
    public void WrongArgumentCountsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void TooLongATextIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(new string('a', 2001), "a").Code);
}
