using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class TemplateCycleTests
{
    [Fact]
    public void TryRead_SplitsAtSemicolonsAndKeepsCommasInTemplates()
    {
        Assert.True(TemplateCycle.TryRead("Hi, {name}; Dear {name}", out var cycle, out var problem));

        Assert.Null(problem);
        Assert.Equal(2, cycle.Count);
    }

    [Fact]
    public void TryRead_WithAnEmptyEntry_SaysSo()
    {
        Assert.False(TemplateCycle.TryRead("{name};", out var cycle, out var problem));

        Assert.Empty(cycle);
        Assert.Equal("--template-cycle has an empty template in its list.", problem);
    }

    [Fact]
    public void TryRead_WithAnUnusableTemplate_NamesIt()
    {
        Assert.False(TemplateCycle.TryRead("{name};hello", out _, out var problem));

        Assert.StartsWith("--template-cycle cannot use 'hello': ", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => TemplateCycle.TryRead(null!, out _, out _));
}
