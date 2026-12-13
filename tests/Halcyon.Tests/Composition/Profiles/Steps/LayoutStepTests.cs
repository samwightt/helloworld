using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class LayoutStepTests
{
    [Fact]
    public void Apply_LaysOutTheGreetingWithTheChosenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };
        var builder = ApplicationBuilder.On(Terminal.Over(output, new StringWriter()));

        new LayoutStep(new GreetingLayout(" ~ ", ".")).Apply(builder).Create().Run();

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullLayout() =>
        Assert.Throws<ArgumentNullException>(() => new LayoutStep(null!));

    [Fact]
    public void LayingOut_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() =>
            ApplicationBuilder.On(Terminal.Over(new StringWriter(), new StringWriter())).LayingOut(null!));

    [Fact]
    public void WithLayout_ChangesOnlyTheLayout()
    {
        var output = new StringWriter { NewLine = "\n" };
        var settings = ApplicationSettings.For(Terminal.Over(output, new StringWriter())).WithLayout(new GreetingLayout("_", "_"));

        settings.Create().Run();

        Assert.Equal("Hello_World_\n", output.ToString());
    }
}
