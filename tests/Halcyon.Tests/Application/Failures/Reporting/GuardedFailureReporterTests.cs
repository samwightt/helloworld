using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Stacking;

namespace Halcyon.Tests.Application.Failures.Reporting;

public class GuardedFailureReporterTests
{
    private sealed class RecordingReporter : IFailureReporter
    {
        public List<Exception> Seen { get; } = [];

        public void Report(Exception failure) => Seen.Add(failure);
    }

    [Fact]
    public void Report_HandsTheInnerReporterTheFailure()
    {
        var inner = new RecordingReporter();
        var failure = new Exception();

        GuardedFailureReporter.Over(inner).Report(failure);

        Assert.Same(failure, Assert.Single(inner.Seen));
    }

    [Fact]
    public void Report_RefusesAMissingFailureBeforeTheInnerReporterStarts()
    {
        var inner = new RecordingReporter();

        var error = Assert.Throws<ArgumentNullException>(() => GuardedFailureReporter.Over(inner).Report(null!));

        Assert.Equal("failure", error.ParamName);
        Assert.Empty(inner.Seen);
    }

    [Fact]
    public void Over_RejectsNull() => Assert.Throws<ArgumentNullException>(() => GuardedFailureReporter.Over(null!));

    [Fact]
    public void Layer_WrapsInTheGuard() =>
        Assert.IsType<GuardedFailureReporter>(FailureReporterLayers.Guarded.Wrap(new RecordingReporter()));

    [Fact]
    public void Safe_GuardsTheReporter() =>
        Assert.IsType<GuardedFailureReporter>(FailureReporterStack.Safe(new RecordingReporter()));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => FailureReporterStack.Safe(null!));

    [Fact]
    public void ReportingPolicy_StillReportsThenAnswersItsCode()
    {
        var inner = new RecordingReporter();
        var failure = new Exception();

        var code = new ReportingFailurePolicy(inner, new ExitCode(70)).Handle(failure);

        Assert.Equal(new ExitCode(70), code);
        Assert.Same(failure, Assert.Single(inner.Seen));
    }
}
