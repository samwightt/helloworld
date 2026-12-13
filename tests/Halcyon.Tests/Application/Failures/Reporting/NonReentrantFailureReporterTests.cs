using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Stacking;

namespace Halcyon.Tests.Application.Failures.Reporting;

public class NonReentrantFailureReporterTests
{
    private sealed class FuncReporter(Action<Exception> work) : IFailureReporter
    {
        public void Report(Exception failure) => work(failure);
    }

    [Fact]
    public void Report_ForwardsSequentialFailures()
    {
        var seen = new List<string>();
        var reporter = NonReentrantFailureReporter.Over(new FuncReporter(e => seen.Add(e.Message)));

        reporter.Report(new InvalidOperationException("a"));
        reporter.Report(new InvalidOperationException("b"));

        Assert.Equal(["a", "b"], seen);
    }

    [Fact]
    public void Report_WhenReportingReportsAgain_NamesTheLoop()
    {
        NonReentrantFailureReporter? reporter = null;
        reporter = NonReentrantFailureReporter.Over(new FuncReporter(e => reporter!.Report(e)));

        var ex = Assert.Throws<InvalidOperationException>(() => reporter.Report(new IOException("x")));

        Assert.Contains("already reporting", ex.Message);
    }

    [Fact]
    public void Report_ReleasesTheGuardWhenTheInnerReporterFails()
    {
        var fail = true;
        var seen = 0;
        var reporter = NonReentrantFailureReporter.Over(new FuncReporter(_ => { if (fail) throw new IOException("closed"); seen++; }));

        Assert.Throws<IOException>(() => reporter.Report(new Exception("1")));
        fail = false;
        reporter.Report(new Exception("2"));

        Assert.Equal(1, seen);
    }

    [Fact]
    public void Stack_Safe_IsIdempotentAndRejectsAMissingFailure()
    {
        var once = FailureReporterStack.Safe(new FuncReporter(_ => { }));

        Assert.Same(once, FailureReporterStack.Safe(once));
        Assert.Throws<ArgumentNullException>(() => once.Report(null!));
    }

    [Fact]
    public void Over_RejectsNullReporter() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantFailureReporter.Over(null!));
}
