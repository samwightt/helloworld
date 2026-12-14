using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NamePipelineTests
{
    private static NamePipeline.Outcome Run(string[] names, params INameStep[] steps) => new NamePipeline(steps).Run(names);

    [Fact]
    public void Run_WithNoSteps_ReturnsTheNames() =>
        Assert.Equal(["b", "a"], Run(["b", "a"]).Names);

    [Fact]
    public void Run_PassesEachStepsResultToTheNext() =>
        Assert.Equal(["B"], Run(["a", "b", "c"], NameSteps.Skip("s", 1), NameSteps.First("f", 1), NameSteps.Titled("t", "x"), NameSteps.Rename("r", [("x b", "B")])).Names);

    [Fact]
    public void Run_StopsAtTheFirstFilterThatLeavesNoOne()
    {
        var outcome = Run(["Ada"], NameSteps.Only("--only", ["Zed"]), NameSteps.Skip("--skip", 1));

        Assert.Equal("--only", outcome.EmptiedBy);
        Assert.Equal(["Ada"], outcome.Names);
    }

    [Fact]
    public void Run_DoesNotTreatAnEmptyReshapeAsAFailure() =>
        Assert.Null(Run(["a"], NameStep.Reshaping("x", _ => [])).EmptiedBy);

    [Fact]
    public void Steps_ListsTheLinksInOrder()
    {
        var first = NameSteps.Unique("a");
        var second = NameSteps.Skip("b", 1);

        Assert.Equal([first, second], new NamePipeline([first, second]).Steps);
    }

    [Fact]
    public void Constructor_RejectsNullStepsAndRun_RejectsNullNames()
    {
        Assert.Throws<ArgumentNullException>(() => new NamePipeline(null!));
        Assert.Throws<ArgumentNullException>(() => new NamePipeline([]).Run(null!));
    }
}
