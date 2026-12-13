using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class ReportingFailurePolicyTests
{
    private sealed class RecordingReporter : IFailureReporter
    {
        public List<Exception> Failures { get; } = [];

        public void Report(Exception failure) => Failures.Add(failure);
    }

    [Fact]
    public void Handle_ReportsTheFailureAndReturnsFailureByDefault()
    {
        var reporter = new RecordingReporter();
        var boom = new InvalidOperationException("boom");

        var code = new ReportingFailurePolicy(reporter).Handle(boom);

        Assert.Equal([boom], reporter.Failures);
        Assert.Equal(ExitCode.Failure, code);
    }

    [Fact]
    public void Handle_ReturnsTheConfiguredCode() =>
        Assert.Equal(new ExitCode(70), new ReportingFailurePolicy(new RecordingReporter(), new ExitCode(70)).Handle(new Exception()));

    [Fact]
    public void Handle_RejectsNullFailure() =>
        Assert.Throws<ArgumentNullException>(() => new ReportingFailurePolicy(new RecordingReporter()).Handle(null!));

    [Fact]
    public void Constructor_RejectsNullReporter() =>
        Assert.Throws<ArgumentNullException>(() => new ReportingFailurePolicy(null!));

    [Fact]
    public void Constructor_RejectsNullCode() =>
        Assert.Throws<ArgumentNullException>(() => new ReportingFailurePolicy(new RecordingReporter(), null!));
}
