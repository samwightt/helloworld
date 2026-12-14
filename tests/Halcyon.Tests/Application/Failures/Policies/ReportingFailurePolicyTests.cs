using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Application.Failures;

public class ReportingFailurePolicyTests
{
    private sealed class RecordingReporter : IFailureReporter
    {
        public List<Exception> Failures { get; } = [];

        public void Report(Exception failure) => Failures.Add(failure);
    }

    [Fact]
    public void To_WritesErrorLinesToTheSinkAndReturnsFailure()
    {
        var error = new StringWriter { NewLine = "\n" };

        var code = ReportingFailurePolicy.To(new TextWriterLineSink(error)).Handle(new InvalidOperationException("boom"));

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: boom\n", error.ToString());
    }

    [Fact]
    public void To_RejectsNullSink() =>
        Assert.Throws<ArgumentNullException>(() => ReportingFailurePolicy.To(null!));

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

    [Fact]
    public void Handle_NamesThePolicyWhenTheFailureIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new ReportingFailurePolicy(new RecordingReporter()).Handle(null!));

        Assert.Contains("ReportingFailurePolicy was asked to report a missing failure.", failure.Message);
    }
}
