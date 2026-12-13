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

        var code = new FailureReportingApplication(new StubApp(() => new ExitCode(7)), error).Run();

        Assert.Equal(new ExitCode(7), code);
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void Run_WhenInnerThrows_ReportsTheMessageAndFails()
    {
        var error = new StringWriter { NewLine = "\n" };
        var app = new FailureReportingApplication(new StubApp(() => throw new InvalidOperationException("boom")), error);

        var code = app.Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(null!, new StringWriter()));

    [Fact]
    public void Constructor_RejectsNullError() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplication(new StubApp(() => ExitCode.Success), null!));
}
