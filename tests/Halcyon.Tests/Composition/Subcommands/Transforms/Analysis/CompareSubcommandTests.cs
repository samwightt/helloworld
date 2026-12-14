using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class CompareSubcommandTests
{
    private static readonly Dictionary<string, string> Files = new()
    {
        ["a.txt"] = "the quick brown fox jumps",
        ["b.txt"] = "the quick red fox leaps",
    };

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new CompareSubcommand(), args, input, new Dictionary<string, string>(Files));

    [Fact]
    public void ItReportsEveryMeasure()
    {
        var (code, output, _) = Run("", "a.txt", "b.txt");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(
            "edit similarity 72.0%\nword overlap 42.9% (3 shared words)\ncosine similarity 60.0%\nlongest common run 10 characters: \"the quick \"\n".Replace("\n", Environment.NewLine),
            output);
    }

    [Fact]
    public void OneTextMayComeFromStandardInput() =>
        Assert.StartsWith("edit similarity 100.0%", Run("the quick brown fox jumps", "-", "a.txt").Out);

    [Fact]
    public void AMissingFileFails() => Assert.Equal(ExitCode.Failure, Run("", "a.txt", "missing.txt").Code);

    [Theory]
    [InlineData("a.txt")]
    [InlineData("a.txt", "b.txt", "a.txt")]
    [InlineData("-", "-")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run("", args).Code);
}
