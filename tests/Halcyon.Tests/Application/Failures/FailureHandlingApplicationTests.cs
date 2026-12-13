using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Application.Failures;

public class FailureHandlingApplicationTests
{
    private sealed class StubApp(Func<ExitCode> run) : IApplication
    {
        public ExitCode Run() => run();
    }

    [Fact]
    public void Guard_ReturnsAnApplicationThatPassesThroughTheInnerCode() =>
        Assert.Equal(new ExitCode(3), FailureHandlingApplication.Guard(new StubApp(() => new ExitCode(3)), ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter()))).Run());

    [Fact]
    public void Guard_RoutesFailuresToThePolicy()
    {
        var error = new StringWriter { NewLine = "\n" };

        var code = FailureHandlingApplication.Guard(new StubApp(() => throw new InvalidOperationException("bad")), ReportingFailurePolicy.To(new TextWriterLineSink(error))).Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: bad\n", error.ToString());
    }

    [Fact]
    public void Guard_RejectsNullArguments()
    {
        var policy = ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplication.Guard(null!, policy));
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplication.Guard(new StubApp(() => ExitCode.Success), null!));
    }

    [Fact]
    public void Run_PassesThroughTheInnerExitCode()
    {
        var error = new StringWriter();

        var code = new FailureHandlingApplication(new StubApp(() => new ExitCode(7)), ReportingFailurePolicy.To(new TextWriterLineSink(error))).Run();

        Assert.Equal(new ExitCode(7), code);
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Run_WhenInnerThrows_ReportsTheMessageAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var app = new FailureHandlingApplication(new StubApp(() => throw new InvalidOperationException("boom")), ReportingFailurePolicy.To(new TextWriterLineSink(error)));

        var code = app.Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    private sealed class RecordingReporter : IFailureReporter
    {
        public List<Exception> Failures { get; } = [];

        public void Report(Exception failure) => Failures.Add(failure);
    }

    [Fact]
    public void Run_WhenInnerThrows_GivesTheExceptionToTheReporter()
    {
        var reporter = new RecordingReporter();
        var boom = new InvalidOperationException("boom");

        new FailureHandlingApplication(new StubApp(() => throw boom), new ReportingFailurePolicy(reporter)).Run();

        Assert.Equal([boom], reporter.Failures);
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingApplication(null!, ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter()))));

    private sealed class FixedPolicy(ExitCode code) : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => code;
    }

    [Fact]
    public void Run_WhenInnerThrows_ReturnsWhateverThePolicyDecides() =>
        Assert.Equal(new ExitCode(3), new FailureHandlingApplication(new StubApp(() => throw new Exception()), new FixedPolicy(new ExitCode(3))).Run());

    [Fact]
    public void Constructor_RejectsNullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingApplication(new StubApp(() => ExitCode.Success), (IFailurePolicy)null!));
}
