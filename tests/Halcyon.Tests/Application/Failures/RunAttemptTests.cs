using Halcyon.Application.Failures.Policies;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class RunAttemptTests
{
    private sealed class StubApp(Func<ExitCode> run) : IApplication
    {
        public ExitCode Run() => run();
    }

    private sealed class RecordingPolicy(ExitCode answer) : IFailurePolicy
    {
        public List<Exception> Handled { get; } = [];

        public ExitCode Handle(Exception failure)
        {
            Handled.Add(failure);
            return answer;
        }
    }

    [Fact]
    public void Resolve_OfACompletedRun_IsTheApplicationsOwnCode()
    {
        var policy = new RecordingPolicy(ExitCode.Failure);

        var code = RunAttempt.Of(new StubApp(() => ExitCode.Of(7))).Resolve(policy);

        Assert.Equal(ExitCode.Of(7), code);
    }

    [Fact]
    public void Resolve_OfACompletedRun_NeverConsultsThePolicy()
    {
        var policy = new RecordingPolicy(ExitCode.Failure);

        RunAttempt.Of(new StubApp(() => ExitCode.Success)).Resolve(policy);

        Assert.Empty(policy.Handled);
    }

    [Fact]
    public void Resolve_OfAFailedRun_AsksThePolicyWithTheOriginalException()
    {
        var boom = new InvalidOperationException("boom");
        var policy = new RecordingPolicy(ExitCode.Of(9));

        var code = RunAttempt.Of(new StubApp(() => throw boom)).Resolve(policy);

        Assert.Equal(ExitCode.Of(9), code);
        Assert.Same(boom, Assert.Single(policy.Handled));
    }

    [Fact]
    public void Of_DoesNotLetAFailureEscape() =>
        Assert.NotNull(RunAttempt.Of(new StubApp(() => throw new IOException("x"))));

    [Fact]
    public void Of_RunsTheApplicationExactlyOnce()
    {
        var runs = 0;
        var attempt = RunAttempt.Of(new StubApp(() => { runs++; return ExitCode.Success; }));

        attempt.Resolve(new RecordingPolicy(ExitCode.Failure));
        attempt.Resolve(new RecordingPolicy(ExitCode.Failure));

        Assert.Equal(1, runs);
    }

    [Fact]
    public void Resolve_WhenThePolicyThrows_ThePolicysFailureIsReportedWithTheOriginal()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("first")));

        var doubled = Assert.Throws<DoubleFailureException>(() => attempt.Resolve(new ThrowingPolicy()));

        Assert.IsType<NotSupportedException>(doubled.Handling);
        Assert.IsType<InvalidOperationException>(doubled.Original);
    }

    private sealed class ThrowingPolicy : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => throw new NotSupportedException("policy broke");
    }

    [Fact]
    public void Of_RejectsNullApplication() =>
        Assert.Throws<ArgumentNullException>(() => RunAttempt.Of(null!));

    [Fact]
    public void Resolve_RejectsNullPolicyForBothOutcomes()
    {
        Assert.Throws<ArgumentNullException>(() => RunAttempt.Of(new StubApp(() => ExitCode.Success)).Resolve(null!));
        Assert.Throws<ArgumentNullException>(() => RunAttempt.Of(new StubApp(() => throw new IOException())).Resolve(null!));
    }

        private sealed class FailingPolicy(Exception thrown) : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => throw thrown;
    }

    [Fact]
    public void Resolve_WhenThePolicyFailsToo_KeepsBothFailuresOriginalFirst()
    {
        var original = new InvalidOperationException("the run failed");
        var handling = new IOException("the report failed");

        var doubled = Assert.Throws<DoubleFailureException>(
            () => RunAttempt.Of(new StubApp(() => throw original)).Resolve(new FailingPolicy(handling)));

        Assert.Equal([original, handling], doubled.InnerExceptions);
        Assert.Same(original, doubled.Original);
        Assert.Same(handling, doubled.Handling);
        Assert.Contains("the run failed", doubled.Message);
    }

    [Fact]
    public void Resolve_WhenThePolicyRethrowsTheOriginal_LetsItPropagateUnchanged()
    {
        var original = new InvalidOperationException("propagate me");

        var thrown = Assert.Throws<InvalidOperationException>(
            () => RunAttempt.Of(new StubApp(() => throw original)).Resolve(new FailingPolicy(original)));

        Assert.Same(original, thrown);
    }
}
