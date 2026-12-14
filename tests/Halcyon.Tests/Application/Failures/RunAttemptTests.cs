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
        Assert.Throws<InvalidOperationException>(() => attempt.Resolve(new RecordingPolicy(ExitCode.Failure)));

        Assert.Equal(1, runs);
    }

    [Fact]
    public void Resolve_ACompletedAttemptASecondTime_SaysHowItWentAndIsRefused()
    {
        var attempt = RunAttempt.Of(new StubApp(() => ExitCode.Failure));
        attempt.Resolve(new RecordingPolicy(ExitCode.Success));

        var refused = Assert.Throws<InvalidOperationException>(() => attempt.Resolve(new RecordingPolicy(ExitCode.Success)));

        Assert.Contains("This attempt (completed with 1 (failure)) was already resolved.", refused.Message);
        Assert.DoesNotContain("twice", refused.Message);
    }

    [Fact]
    public void Resolve_AFailedAttemptASecondTime_DoesNotReportTheFailureTwice()
    {
        var policy = new RecordingPolicy(ExitCode.Failure);
        var attempt = RunAttempt.Of(new StubApp(() => throw new ArgumentException("bad")));
        attempt.Resolve(policy);

        var refused = Assert.Throws<InvalidOperationException>(() => attempt.Resolve(policy));

        Assert.Contains("(failed with ArgumentException: bad)", refused.Message);
        Assert.EndsWith("Resolving it again would report the failure twice.", refused.Message);
        Assert.Single(policy.Handled);
    }

    [Fact]
    public void Resolve_AfterThePolicyThrew_StillCountsAsResolved()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("first")));
        Assert.ThrowsAny<Exception>(() => attempt.Resolve(new ThrowingPolicy()));

        Assert.Throws<InvalidOperationException>(() => attempt.Resolve(new RecordingPolicy(ExitCode.Failure)));
    }

    [Fact]
    public void Resolve_RejectsANullPolicyWithoutUsingUpTheAttempt()
    {
        var attempt = RunAttempt.Of(new StubApp(() => ExitCode.Success));

        Assert.Throws<ArgumentNullException>(() => attempt.Resolve(null!));

        Assert.Equal(ExitCode.Success, attempt.Resolve(new RecordingPolicy(ExitCode.Failure)));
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

    [Fact]
    public void Resolve_OfAFailureWithALongMessage_QuotesItShortenedOnOneLine()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException("line one\nline two " + new string('x', 200))));
        attempt.Resolve(new RecordingPolicy(ExitCode.Failure));

        var refused = Assert.Throws<InvalidOperationException>(() => attempt.Resolve(new RecordingPolicy(ExitCode.Failure)));

        Assert.Contains("failed with InvalidOperationException: line one line two xxx", refused.Message);
        Assert.Contains("…)", refused.Message);
    }

    [Fact]
    public void Resolve_OfAFailureWithNoMessage_NamesJustTheType()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new InvalidOperationException(" ")));
        attempt.Resolve(new RecordingPolicy(ExitCode.Failure));

        Assert.Contains("(failed with InvalidOperationException)", Assert.Throws<InvalidOperationException>(() => attempt.Resolve(new RecordingPolicy(ExitCode.Failure))).Message);
    }

    [Fact]
    public void Of_AnApplicationThatReturnsNoExitCode_IsAFailureTheNamedPolicyHandles()
    {
        var policy = new RecordingPolicy(ExitCode.Failure);

        var code = RunAttempt.Of(new StubApp(() => null!)).Resolve(policy);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("StubApp finished without an exit code.", Assert.Single(policy.Handled).Message);
    }

    private sealed class NullPolicy : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => null!;
    }

    [Fact]
    public void Resolve_WhenThePolicyChoosesNoCode_IsADoubleFailureNamingThePolicy()
    {
        var attempt = RunAttempt.Of(new StubApp(() => throw new ArgumentException("bad")));

        var failure = Assert.Throws<DoubleFailureException>(() => attempt.Resolve(new NullPolicy()));

        Assert.Contains("NullPolicy chose no exit code for an attempt that failed with ArgumentException: bad.", failure.Message + failure.InnerException?.Message);
    }
}
