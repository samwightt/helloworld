using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class TuringMachineTests
{
    private const string Increment = "inc 1 -> 1 R inc\ninc 0 -> 0 R inc\ninc _ -> _ L back\nback 1 -> 0 L back\nback 0 -> 1 S halt\nback _ -> 1 S halt\n";

    [Theory]
    [InlineData("1011", "1100")]
    [InlineData("111", "1000")]
    [InlineData("0", "1")]
    public void TheIncrementerAddsOne(string tape, string expected)
    {
        var run = TuringMachine.Parse(Increment).Run(tape, 1000);

        Assert.Equal(TuringMachine.Outcome.Halted, run.Outcome);
        Assert.Equal(expected, run.Tape);
    }

    [Fact]
    public void TheThreeStateBusyBeaverWritesSixOnesInTwelveSteps()
    {
        const string Beaver = "A _ -> 1 R B\nA 1 -> 1 L C\nB _ -> 1 L A\nB 1 -> 1 R B\nC _ -> 1 L B\nC 1 -> 1 S halt\n";
        var run = TuringMachine.Parse(Beaver).Run(string.Empty, 100);

        Assert.Equal(TuringMachine.Outcome.Halted, run.Outcome);
        Assert.Equal(13, run.Steps);
        Assert.Equal("111111", run.Tape);
    }

    [Fact]
    public void ALoopHitsTheStepLimit()
    {
        var run = TuringMachine.Parse("a _ -> _ R a").Run(string.Empty, 50);

        Assert.Equal(TuringMachine.Outcome.StepLimit, run.Outcome);
        Assert.Equal(50, run.Steps);
    }

    [Fact]
    public void AMissingRuleLeavesTheMachineStuck()
    {
        var run = TuringMachine.Parse("a 1 -> 1 R a").Run("12", 50);

        Assert.Equal(TuringMachine.Outcome.Stuck, run.Outcome);
        Assert.Equal("a", run.State);
        Assert.Equal(1, run.Steps);
    }

    [Fact]
    public void TheTraceMarksTheHead()
    {
        var run = TuringMachine.Parse("a 1 -> 0 R halt").Run("1", 10, true);

        Assert.Equal(["[1]", "0[_]"], run.Trace.Select(snapshot => snapshot.Tape));
        Assert.Equal([0, 1], run.Trace.Select(snapshot => snapshot.Step));
    }

    [Fact]
    public void CommentsBlankLinesAndArrowSpacingAreAccepted()
    {
        var machine = TuringMachine.Parse("# flip\n\nq 0->1 R q # go\nq 1 -> 0 R q\n", "q");

        Assert.Equal(2, machine.RuleCount);
        Assert.Equal("q", machine.StartState);
    }

    [Fact]
    public void TheStartStateCanBeChosen() => Assert.Equal("b", TuringMachine.Parse("a _ -> _ S a\nb _ -> _ S b", "b").StartState);

    [Theory]
    [InlineData("")]
    [InlineData("a 1 -> 1 R")]
    [InlineData("a 1 -> 1 X b")]
    [InlineData("a 11 -> 1 R b")]
    [InlineData("a 1 -> 1 R b\na 1 -> 0 L b")]
    public void BadTablesAreRefused(string text) => Assert.Throws<FormatException>(() => TuringMachine.Parse(text));

    [Fact]
    public void NegativeLimitsAreRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => TuringMachine.Parse("a _ -> _ S a").Run(string.Empty, -1));
}
