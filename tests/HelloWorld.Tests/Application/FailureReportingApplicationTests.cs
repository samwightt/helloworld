using HelloWorld.Output;
using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class FailureReportingApplicationTests
{
    private sealed class StubApp(Func<ExitCode> run) : IApplication
    {
        public ExitCode Run() => run();
    }

    [Fact]
    public void Run_PassesThroughTheInnerExitCode()
    {
        var error = new StringWriter();

        var code = new FailureReportingApplication(new StubApp(() => new ExitCode(7)), new TextFailureReporter(new TextWriterLineSink(error))).Run();

        Assert.Equal(new ExitCode(7), code);
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Run_WhenInnerThrows_ReportsTheMessageAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var app = new FailureReportingApplication(new StubApp(() => throw new InvalidOperationException("boom")), new TextFailureReporter(new TextWriterLineSink(error)));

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

        new FailureReportingApplication(new StubApp(() => throw boom), reporter).Run();

        Assert.Equal([boom], reporter.Failures);
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(null!, new TextFailureReporter(new TextWriterLineSink(new StringWriter()))));

    [Fact]
    public void Constructor_RejectsNullReporter() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(new StubApp(() => ExitCode.Success), (IFailureReporter)null!));

    [Fact]
    public void Run_WhenInnerThrows_ReturnsTheConfiguredFailureCode()
    {
        var app = new FailureReportingApplication(new StubApp(() => throw new InvalidOperationException("boom")), new RecordingReporter(), new ExitCode(70));

        Assert.Equal(new ExitCode(70), app.Run());
    }

    [Fact]
    public void Constructor_RejectsNullFailureCode() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(new StubApp(() => ExitCode.Success), new RecordingReporter(), null!));

    private sealed class FixedPolicy(ExitCode code) : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => code;
    }

    [Fact]
    public void Run_WhenInnerThrows_ReturnsWhateverThePolicyDecides() =>
        Assert.Equal(new ExitCode(3), new FailureReportingApplication(new StubApp(() => throw new Exception()), new FixedPolicy(new ExitCode(3))).Run());

    [Fact]
    public void Constructor_RejectsNullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(new StubApp(() => ExitCode.Success), (IFailurePolicy)null!));
}
