using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class FailureReportingDecoratorTests
{
    private sealed class StubFactory(Func<ExitCode> run) : IApplicationFactory
    {
        private sealed class Stub(Func<ExitCode> run) : IApplication
        {
            public ExitCode Run() => run();
        }

        public IApplication Create() => new Stub(run);
    }

    [Fact]
    public void Decorate_ReportsFailuresOnTheTerminalErrorSink()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        var decorator = new FailureReportingDecorator(Terminal.Over(output, error));

        var code = decorator.Decorate(new StubFactory(() => throw new InvalidOperationException("boom"))).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Decorate_PassesThroughSuccess()
    {
        var decorator = new FailureReportingDecorator(Terminal.Over(new StringWriter(), new StringWriter()));

        Assert.Equal(new ExitCode(4), decorator.Decorate(new StubFactory(() => new ExitCode(4))).Create().Run());
    }

    [Fact]
    public void Decorate_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() =>
            new FailureReportingDecorator(Terminal.Over(new StringWriter(), new StringWriter())).Decorate(null!));

    [Fact]
    public void Constructor_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingDecorator(null!));

    [Fact]
    public void On_CreatesAStageThatReportsOnTheTerminalErrorSink()
    {
        var error = new StringWriter { NewLine = "\n" };
        var stage = FailureReportingDecorator.On(Terminal.Over(new StringWriter(), error));

        var code = stage.Decorate(new StubFactory(() => throw new InvalidOperationException("bang"))).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: bang\n", error.ToString());
    }

    [Fact]
    public void On_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => FailureReportingDecorator.On(null!));
}
