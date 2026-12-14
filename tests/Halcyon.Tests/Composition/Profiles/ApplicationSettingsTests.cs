using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class ApplicationSettingsTests
{
    private static Terminal AnyTerminal() => Terminal.Over(new StringWriter(), new StringWriter());

    [Fact]
    public void For_UsesTheDefaultGreetingAndDoesNotReportFailures()
    {
        var terminal = AnyTerminal();

        var settings = ApplicationSettings.For(terminal);

        Assert.Same(terminal, settings.Terminal);
        Assert.Same(Greeting.HelloWorld, settings.Source);
        Assert.Same(FailureHandling.Propagate, settings.FailureHandling);
    }

    [Fact]
    public void WithSource_ReplacesOnlyTheSource()
    {
        var original = ApplicationSettings.For(AnyTerminal());
        var source = Salutation.Hello.Greet(new Recipient("Sam"));

        var changed = original.WithSource(source);

        Assert.Same(source, changed.Source);
        Assert.Same(original.Terminal, changed.Terminal);
        Assert.Same(Greeting.HelloWorld, original.Source);
    }

    [Fact]
    public void For_RejectsNullTerminalAndFailureHandlingIsPropagateByDefault()
    {
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(null!));
        Assert.Same(FailureHandling.Propagate, ApplicationSettings.For(AnyTerminal()).FailureHandling);
    }

    [Fact]
    public void WithDelivery_ReplacesTheDeliveryAndKeepsTheFailureHandling()
    {
        var original = ApplicationSettings.For(AnyTerminal()).WithFailureHandling(FailureHandling.Report);
        var otherTerminal = AnyTerminal();
        var source = Salutation.Hello.Greet(new Recipient("Sam"));

        var changed = original.WithDelivery(new GreetingDelivery(source, otherTerminal));

        Assert.Same(otherTerminal, changed.Terminal);
        Assert.Same(source, changed.Source);
        Assert.Same(FailureHandling.Report, changed.FailureHandling);
        Assert.NotSame(otherTerminal, original.Terminal);
    }

    [Fact]
    public void WithDelivery_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).WithDelivery(null!));

    [Fact]
    public void ToGreetingFactory_CreatesAnApplicationGreetingOnTheTerminalOutput()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter();
        var settings = ApplicationSettings.For(Terminal.Over(output, error))
            .WithSource(Salutation.Hello.Greet(new Recipient("Sam")));

        var code = settings.ToGreetingFactory().Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, code);
        Assert.Equal("Hello, Sam!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void ToGreetingFactory_DoesNotDecorateFailures()
    {
        var settings = ApplicationSettings.For(AnyTerminal()).WithSource(new ThrowingSource()).WithFailureHandling(FailureHandling.Report);

        Assert.Throws<InvalidOperationException>(() => settings.ToGreetingFactory().Create().Run());
    }

    private sealed class ThrowingSource : IGreetingSource
    {
        public Greeting Next() => throw new InvalidOperationException("boom");
    }

    [Fact]
    public void Assemble_WithoutReporting_LetsFailuresEscape()
    {
        var settings = ApplicationSettings.For(AnyTerminal()).WithSource(new ThrowingSource());

        Assert.Throws<InvalidOperationException>(() => settings.Assemble().Create().Run());
    }

    [Fact]
    public void Assemble_WithReporting_ReportsFailuresOnErrorAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var settings = ApplicationSettings.For(Terminal.Over(new StringWriter(), error))
            .WithSource(new ThrowingSource())
            .WithFailureHandling(FailureHandling.Report);

        var code = settings.Assemble().Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Assemble_WithReporting_StillDeliversTheGreetingOnSuccess()
    {
        var output = new StringWriter { NewLine = "\n" };
        var settings = ApplicationSettings.For(Terminal.Over(output, new StringWriter())).WithFailureHandling(FailureHandling.Report);

        var code = settings.Assemble().Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullFailureHandling() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).WithFailureHandling(null!));

    [Fact]
    public void WithFailureHandling_ReplacesOnlyTheHandlingAndCanRevertIt()
    {
        var original = ApplicationSettings.For(AnyTerminal()).WithFailureHandling(FailureHandling.Report);

        var reverted = original.WithFailureHandling(FailureHandling.Propagate);

        Assert.Same(FailureHandling.Propagate, reverted.FailureHandling);
        Assert.Same(FailureHandling.Report, original.FailureHandling);
        Assert.Same(original.Source, reverted.Source);
        Assert.Same(original.Terminal, reverted.Terminal);
    }

    [Fact]
    public void WithFailureHandling_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).WithFailureHandling(null!));

    [Fact]
    public void For_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(null!));

    [Fact]
    public void WithSource_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).WithSource(null!));

    [Fact]
    public void Create_ReturnsAnApplicationThatDeliversTheGreeting()
    {
        var output = new StringWriter { NewLine = "\n" };
        var settings = ApplicationSettings.For(Terminal.Over(output, new StringWriter()));

        var code = settings.Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Create_AppliesTheFailureHandling()
    {
        var error = new StringWriter { NewLine = "\n" };
        var settings = ApplicationSettings.For(Terminal.Over(new StringWriter(), error))
            .WithSource(new ThrowingSource())
            .WithFailureHandling(FailureHandling.Report);

        var code = settings.Create().Run();

        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Create_ReturnsAFreshApplicationEachTime()
    {
        var settings = ApplicationSettings.For(AnyTerminal());

        Assert.NotSame(settings.Create(), settings.Create());
    }

    private sealed class OtherLayout : Halcyon.Output.Formatting.IGreetingFormatter
    {
        public string Format(Greeting greeting) => "other";
    }

    [Fact]
    public void ChangedFrom_IsEmptyForTheSameSettings()
    {
        var settings = ApplicationSettings.For(AnyTerminal());

        Assert.Empty(settings.ChangedFrom(settings));
        Assert.Empty(settings.WithFailureHandling(FailureHandling.Propagate).ChangedFrom(settings));
    }

    [Fact]
    public void ChangedFrom_NamesEachChoiceThatIsADifferentObject()
    {
        var before = ApplicationSettings.For(AnyTerminal());
        var after = before.WithLayout(new OtherLayout()).WithFailureHandling(FailureHandling.Report);

        Assert.Equal(["IGreetingFormatter", "FailureHandling"], after.ChangedFrom(before));
        Assert.Equal(["IGreetingSource"], before.WithSource(Salutation.Hello.Greet(new Recipient("X"))).ChangedFrom(before));
    }

    [Fact]
    public void ChangedFrom_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).ChangedFrom(null!));

    [Fact]
    public void ChangedFrom_SaysThereIsNothingToCompareWith()
    {
        var settings = ApplicationSettings.For(Halcyon.Output.Terminals.Terminal.Over(new StringWriter(), new StringWriter()));

        var failure = Assert.Throws<ArgumentNullException>(() => settings.ChangedFrom(null!));

        Assert.Contains("no earlier settings to compare", failure.Message);
    }

    [Fact]
    public void GreetingDelivery_NamesItselfWhenAPartIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new GreetingDelivery(null!, Halcyon.Output.Terminals.Terminal.Over(new StringWriter(), new StringWriter())));

        Assert.Contains("A GreetingDelivery needs an IGreetingSource, and 'source' was null.", failure.Message);
    }
}
