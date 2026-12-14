using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands.Generators.Games;
using Halcyon.Composition.Subcommands.Generators.Simulations;
using Halcyon.Composition.Subcommands.Generators.Utilities;
using Halcyon.Composition.Subcommands.Scripting;
using Halcyon.Composition.Subcommands.Transforms;
using Halcyon.Composition.Subcommands.Transforms.Layout;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Tests.Composition.Subcommands.Scripting;

public class PipeSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new PipeSubcommand(), args, input, files);

    [Fact]
    public void AStageReadsThePreviousStagesOutput() =>
        Assert.Equal("a\nb\n", Run(["lines --reverse", "lines --sort"], "b\na\n").Out);

    [Fact]
    public void ItChainsSeveralStagesAndMatchesRunningThemByHand()
    {
        var lorem = SubcommandTestHost.Run(new LoremSubcommand(), ["--words", "30", "--seed", "1"]).Out;
        var expected = SubcommandTestHost.Run(new StatsSubcommand(), ["--top", "2"], lorem).Out;

        var (code, output, _) = Run(["lorem --words 30 --seed 1", "stats --top 2"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(expected, output);
    }

    [Fact]
    public void TheFirstStageReadsTheCommandsOwnInput() =>
        Assert.Equal("1  b\n2  a\n", Run(["lines --reverse", "lines --number"], "a\nb\n").Out);

    [Fact]
    public void ASingleStageWorks() => Assert.Equal("x\n", Run(["lines --take 1"], "x\ny\n").Out);

    [Fact]
    public void QuotedArgumentsSurvive() =>
        Assert.Equal("one two\n", Run(["pattern 'one two'"]).Out);

    [Fact]
    public void ItStopsAtTheFirstFailingStage()
    {
        var (code, output, error) = Run(["lines --take 1", "diff - -", "lines"], "x\n");

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains("halcyon pipe: stage 2 (diff) exited with code 2.", error);
    }

    [Fact]
    public void AFailingStageReportsItsOwnMessageToo()
    {
        var (code, _, error) = Run(["lines nope.txt"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("halcyon lines: cannot read 'nope.txt'", error);
        Assert.Contains("stage 1 (lines) exited with code 1.", error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("nope")]
    [InlineData("pipe lines")]
    [InlineData("lines 'open")]
    public void BadStagesAreRefusedBeforeAnythingRuns(string stage)
    {
        var (code, output, error) = Run(["lines", stage]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains("Stage 2", error);
        Assert.Contains("Usage: halcyon pipe", error);
    }

    [Fact]
    public void NoStagesIsRefused()
    {
        var (code, _, error) = Run([]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Give at least one stage", error);
    }
}
