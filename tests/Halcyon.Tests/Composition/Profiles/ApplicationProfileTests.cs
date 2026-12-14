using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class ApplicationProfileTests
{
    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("boom");
    }

    private sealed class BrokenWriter : StringWriter
    {
        public override void WriteLine(string? value) => throw new InvalidOperationException("boom");
    }

    [Fact]
    public void Production_ReportsFailuresOnTheErrorSinkAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var builder = ApplicationBuilder.On(Terminal.Over(new BrokenWriter(), error));

        var code = ApplicationProfile.Production.Configure(builder).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: Could not write the greeting \"Hello World\" (caused by: boom)\n", error.ToString());
    }

    [Fact]
    public void Production_DeliversTheDefaultGreetingEvenIfTheBuilderChoseAnotherOne()
    {
        var output = new StringWriter { NewLine = "\n" };
        var builder = ApplicationBuilder.On(Terminal.Over(output, new StringWriter())).Delivering(new ThrowingSource());

        ApplicationProfile.Production.Configure(builder).Create().Run();

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Production_StillDeliversTheDefaultGreeting()
    {
        var output = new StringWriter { NewLine = "\n" };

        var code = ApplicationProfile.Production.Configure(ApplicationBuilder.On(Terminal.Over(output, new StringWriter()))).Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Configure_DoesNotChangeTheBuilderItWasGiven()
    {
        var builder = ApplicationBuilder.On(Terminal.Over(new StringWriter(), new StringWriter())).Delivering(new ThrowingSource());

        ApplicationProfile.Production.Configure(builder);

        Assert.Throws<InvalidOperationException>(() => builder.Create().Run());
    }

    [Fact]
    public void Configure_RejectsNullBuilder() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationProfile.Production.Configure(null!));

    [Fact]
    public void ToString_NamesTheProfile() =>
        Assert.Equal("Production", ApplicationProfile.Production.ToString());

    [Fact]
    public void BuilderOn_StartsAConfiguredBuilderOverTheTerminal()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var builder = ApplicationProfile.Production.BuilderOn(Terminal.Over(output, error));

        Assert.Equal(ExitCode.Success, builder.Create().Run());
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
        Assert.Equal(ExitCode.Failure, builder.Delivering(new ThrowingSource()).Create().Run());
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void BuilderOn_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationProfile.Production.BuilderOn(null!));

    [Fact]
    public void FactoryOn_CreatesApplicationsUnderTheProfile()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var factory = ApplicationProfile.Production.FactoryOn(Terminal.Over(output, error));

        Assert.Equal(ExitCode.Success, factory.Create().Run());
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void FactoryOn_CreatesAFreshApplicationEachTime()
    {
        var factory = ApplicationProfile.Production.FactoryOn(Terminal.Over(new StringWriter(), new StringWriter()));

        Assert.NotSame(factory.Create(), factory.Create());
    }

    [Fact]
    public void FactoryOn_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationProfile.Production.FactoryOn(null!));

    [Fact]
    public void Production_IsASingleton() =>
        Assert.Same(ApplicationProfile.Production, ApplicationProfile.Production);

    [Fact]
    public void Production_IsAnApplicationProfileOfItsOwnConcreteType()
    {
        Assert.IsAssignableFrom<ApplicationProfile>(ApplicationProfile.Production);
        Assert.NotEqual(typeof(ApplicationProfile), ApplicationProfile.Production.GetType());
    }

    [Fact]
    public void Configure_NamesTheProfileWhenThereIsNoBuilder()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ApplicationProfile.Production.Configure(null!));

        Assert.Equal("builder", failure.ParamName);
        Assert.Contains("profile has no application builder to configure", failure.Message);
    }
}
