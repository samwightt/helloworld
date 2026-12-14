using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class AlignSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new AlignSubcommand(), args);

    [Fact]
    public void ItShowsBothSequencesTheMatchLineAndTheScore()
    {
        var (code, output, _) = Run("kitten", "sitting");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("kitten-\n.|||.|\nsitting\nscore 1\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void ScoreAloneCanBePrinted() => Assert.Equal("1" + Environment.NewLine, Run("kitten", "sitting", "--score").Out);

    [Fact]
    public void TheScoresCanBeChosen() => Assert.Equal("0" + Environment.NewLine, Run("abc", "ab", "--gap", "-2", "--score").Out);

    [Fact]
    public void IgnoreCaseMatchesDifferentCases() => Assert.Equal("3" + Environment.NewLine, Run("ABC", "abc", "--ignore-case", "--score").Out);

    [Theory]
    [InlineData("only")]
    [InlineData("a", "b", "c")]
    [InlineData("a", "b", "--gap", "500")]
    [InlineData("a", "b", "--match", "x")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);

    [Fact]
    public void AnOverlongSequenceIsAUsageError() => Assert.Equal(SubcommandCatalog.UsageError, Run(new string('a', 2001), "a").Code);
}
