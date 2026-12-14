using Halcyon.Domain.Graphs;

namespace Halcyon.Tests.Domain.Graphs;

public class CriticalPathTests
{
    private const string Project = "design 3\nbuild 5 : design\ndocs 2 : design\ntest 2 : build\nrelease 1 : test docs\n";

    private static CriticalPath Plan(string text) => CriticalPath.Plan(CriticalPath.Parse(text));

    [Fact]
    public void ItFindsTheProjectLengthAndCriticalPath()
    {
        var plan = Plan(Project);

        Assert.Equal(11, plan.Length);
        Assert.Equal(["design", "build", "test", "release"], plan.Tasks.Where(t => t.Critical).Select(t => t.Name));
    }

    [Fact]
    public void ANonCriticalTaskHasSlack()
    {
        var docs = Plan(Project).Tasks.Single(t => t.Name == "docs");

        Assert.Equal(3, docs.EarliestStart);
        Assert.Equal(5, docs.Slack);
        Assert.False(docs.Critical);
    }

    [Fact]
    public void TasksComeAfterTheirDependencies()
    {
        var names = Plan("c 1 : b\nb 1 : a\na 1").Tasks.Select(t => t.Name).ToList();

        Assert.Equal(["a", "b", "c"], names);
    }

    [Fact]
    public void IndependentTasksRunInParallel()
    {
        var plan = Plan("a 4\nb 6\nc 2");

        Assert.Equal(6, plan.Length);
        Assert.Equal(["b"], plan.Tasks.Where(t => t.Critical).Select(t => t.Name));
    }

    [Fact]
    public void ParsingAcceptsCommasCommentsAndFractions()
    {
        var tasks = CriticalPath.Parse("# plan\na 1.5\n\nb 2 : a, c # note\nc 0");

        Assert.Equal(1.5, tasks[0].Duration);
        Assert.Equal(["a", "c"], tasks[1].Dependencies);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("a x")]
    [InlineData("a -1")]
    [InlineData("a 1 : b : c")]
    [InlineData("a 1\na 2")]
    [InlineData("")]
    public void BadLinesAreRefused(string text) => Assert.Throws<FormatException>(() => CriticalPath.Parse(text));

    [Theory]
    [InlineData("a 1 : ghost")]
    [InlineData("a 1 : a")]
    [InlineData("a 1 : b\nb 1 : a")]
    public void BadDependenciesAreRefused(string text) => Assert.Throws<ArgumentException>(() => Plan(text));
}
