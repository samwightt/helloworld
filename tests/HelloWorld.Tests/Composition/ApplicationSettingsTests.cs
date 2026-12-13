using HelloWorld.Composition;
using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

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
        Assert.False(settings.ReportsFailures);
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
    public void WithFailureReporting_TurnsReportingOnWithoutMutating()
    {
        var original = ApplicationSettings.For(AnyTerminal());

        var changed = original.WithFailureReporting();

        Assert.True(changed.ReportsFailures);
        Assert.False(original.ReportsFailures);
        Assert.Same(original.Source, changed.Source);
    }

    [Fact]
    public void Constructor_RejectsNullTerminalAndSource()
    {
        Assert.Throws<ArgumentNullException>(() => new ApplicationSettings(null!, Greeting.HelloWorld, false));
        Assert.Throws<ArgumentNullException>(() => new ApplicationSettings(AnyTerminal(), null!, false));
    }

    [Fact]
    public void For_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(null!));

    [Fact]
    public void WithSource_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationSettings.For(AnyTerminal()).WithSource(null!));
}
