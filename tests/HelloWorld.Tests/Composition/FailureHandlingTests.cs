using HelloWorld.Application;
using HelloWorld.Composition;
using HelloWorld.Output;

namespace HelloWorld.Tests.Composition;

public class FailureHandlingTests
{
    private sealed class ThrowingApp : IApplication
    {
        public ExitCode Run() => throw new InvalidOperationException("boom");
    }

    private sealed class ThrowingFactory : IApplicationFactory
    {
        public IApplication Create() => new ThrowingApp();
    }

    [Fact]
    public void Propagate_AddsNoStages()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        var factory = FailureHandling.Propagate.Extend(DecoratorStack.Empty, terminal).Apply(new ThrowingFactory());

        Assert.Throws<InvalidOperationException>(() => factory.Create().Run());
    }

    [Fact]
    public void Report_ReportsOnTheErrorSinkAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var terminal = Terminal.Over(new StringWriter(), error);

        var code = FailureHandling.Report.Extend(DecoratorStack.Empty, terminal).Apply(new ThrowingFactory()).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void ToString_NamesTheChoice()
    {
        Assert.Equal("Propagate", FailureHandling.Propagate.ToString());
        Assert.Equal("Report", FailureHandling.Report.ToString());
    }

    [Fact]
    public void Extend_RejectsNullArguments()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => FailureHandling.Report.Extend(null!, terminal));
        Assert.Throws<ArgumentNullException>(() => FailureHandling.Report.Extend(DecoratorStack.Empty, null!));
    }

    [Fact]
    public void StackFor_Propagate_IsEmpty()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        var factory = new ThrowingFactory();

        Assert.Same(factory, FailureHandling.Propagate.StackFor(terminal).Apply(factory));
    }

    [Fact]
    public void StackFor_Report_HoldsTheReportingStage()
    {
        var error = new StringWriter { NewLine = "\n" };
        var terminal = Terminal.Over(new StringWriter(), error);

        var code = FailureHandling.Report.StackFor(terminal).Apply(new ThrowingFactory()).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void StackFor_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => FailureHandling.Report.StackFor(null!));

    [Fact]
    public void Decorate_Propagate_ReturnsTheFactoryItself()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        var factory = new ThrowingFactory();

        Assert.Same(factory, FailureHandling.Propagate.Decorate(factory, terminal));
    }

    [Fact]
    public void Decorate_Report_ReportsFailuresOnTheErrorSink()
    {
        var error = new StringWriter { NewLine = "\n" };
        var terminal = Terminal.Over(new StringWriter(), error);

        var code = FailureHandling.Report.Decorate(new ThrowingFactory(), terminal).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Decorate_RejectsNullArguments()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => FailureHandling.Report.Decorate(null!, terminal));
        Assert.Throws<ArgumentNullException>(() => FailureHandling.Report.Decorate(new ThrowingFactory(), null!));
    }
}
