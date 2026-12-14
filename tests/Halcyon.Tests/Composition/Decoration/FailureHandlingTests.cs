using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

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

    [Fact]
    public void Choices_AreDistinctSingletons()
    {
        Assert.NotSame(FailureHandling.Propagate, FailureHandling.Report);
        Assert.Same(FailureHandling.Report, FailureHandling.Report);
        Assert.NotEqual(FailureHandling.Propagate.GetType(), FailureHandling.Report.GetType());
    }

    [Fact]
    public void Extend_Propagate_ReturnsTheSameStack()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        Assert.Same(DecoratorStack.Empty, FailureHandling.Propagate.Extend(DecoratorStack.Empty, terminal));
    }

    [Fact]
    public void Extend_Report_ReturnsANewStackAndLeavesTheOriginalAlone()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        var extended = FailureHandling.Report.Extend(DecoratorStack.Empty, terminal);

        Assert.NotSame(DecoratorStack.Empty, extended);
        var factory = new ThrowingFactory();
        Assert.Same(factory, DecoratorStack.Empty.Apply(factory));
    }

    [Fact]
    public void NullArguments_SayWhatTheChoiceLacked()
    {
        var terminal = Halcyon.Output.Terminals.Terminal.Over(new StringWriter(), new StringWriter());
        var stack = Assert.Throws<ArgumentNullException>(() => FailureHandling.Propagate.Extend(null!, terminal));
        var report = Assert.Throws<ArgumentNullException>(() => FailureHandling.Propagate.Extend(DecoratorStack.Empty, null!));
        var factory = Assert.Throws<ArgumentNullException>(() => FailureHandling.Propagate.Decorate(null!, terminal));

        Assert.Contains("Propagate has no decorator stack to extend", stack.Message);
        Assert.Contains("Propagate needs a terminal to report failures to", report.Message);
        Assert.Contains("Propagate has no application factory to decorate", factory.Message);
    }
}
