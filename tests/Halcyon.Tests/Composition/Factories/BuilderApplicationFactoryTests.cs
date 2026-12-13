using Halcyon.Composition.Factories;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Factories;

public class BuilderApplicationFactoryTests
{
    [Fact]
    public void Create_RunsTheApplicationTheBuilderDescribes()
    {
        var output = new StringWriter { NewLine = "\n" };
        var factory = new BuilderApplicationFactory(ApplicationBuilder.On(Terminal.Over(output, new StringWriter())));

        var code = factory.Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Create_ReturnsAFreshApplicationEachTime()
    {
        var factory = new BuilderApplicationFactory(ApplicationBuilder.On(Terminal.Over(new StringWriter(), new StringWriter())));

        Assert.NotSame(factory.Create(), factory.Create());
    }

    private sealed class ThrowingSource : Halcyon.Domain.Sources.IGreetingSource
    {
        public Halcyon.Domain.Greeting Next() => throw new InvalidOperationException("boom");
    }

    [Fact]
    public void Create_KeepsTheBuildersFailureHandling()
    {
        var error = new StringWriter { NewLine = "\n" };
        var builder = ApplicationProfile.Production.BuilderOn(Terminal.Over(new StringWriter(), error))
            .Delivering(new ThrowingSource());
        var factory = new BuilderApplicationFactory(builder);

        builder.HandlingFailures(FailureHandling.Propagate);
        var code = factory.Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullBuilder() =>
        Assert.Throws<ArgumentNullException>(() => new BuilderApplicationFactory(null!));
}
