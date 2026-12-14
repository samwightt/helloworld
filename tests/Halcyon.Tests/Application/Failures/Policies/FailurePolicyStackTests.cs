using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application.Failures.Stacking;

namespace Halcyon.Tests.Application.Failures.Policies;

public class FailurePolicyStackTests
{
    private sealed class RecordingPolicy(ExitCode? answer) : IFailurePolicy
    {
        public List<Exception> Seen { get; } = [];

        public ExitCode Handle(Exception failure)
        {
            Seen.Add(failure);
            return answer!;
        }
    }

    private sealed class StubApp(Func<ExitCode> run) : IApplication
    {
        public ExitCode Run() => run();
    }

    [Fact]
    public void Checked_PassesTheInnerCodeThrough()
    {
        var policy = CheckedFailurePolicy.Over(new RecordingPolicy(new ExitCode(4)));

        Assert.Equal(new ExitCode(4), policy.Handle(new InvalidOperationException()));
    }

    [Fact]
    public void Checked_WhenTheInnerPolicyAnswersNothing_FailsWithANamedBreach()
    {
        var policy = CheckedFailurePolicy.Over(new RecordingPolicy(null));

        var error = Assert.Throws<InvalidOperationException>(() => policy.Handle(new Exception()));

        Assert.Equal("The failure policy RecordingPolicy answered no exit code. It answered nothing itself.", error.Message);
    }

    [Fact]
    public void Guarded_RefusesAMissingFailureBeforeTheInnerPolicyStarts()
    {
        var inner = new RecordingPolicy(ExitCode.Failure);

        var error = Assert.Throws<ArgumentNullException>(() => GuardedFailurePolicy.Over(inner).Handle(null!));

        Assert.Equal("failure", error.ParamName);
        Assert.Empty(inner.Seen);
    }

    [Fact]
    public void Guarded_HandsTheInnerPolicyTheFailure()
    {
        var inner = new RecordingPolicy(ExitCode.Failure);
        var failure = new Exception();

        GuardedFailurePolicy.Over(inner).Handle(failure);

        Assert.Same(failure, Assert.Single(inner.Seen));
    }

    [Fact]
    public void Over_RejectsNullPolicies()
    {
        Assert.Throws<ArgumentNullException>(() => CheckedFailurePolicy.Over(null!));
        Assert.Throws<ArgumentNullException>(() => GuardedFailurePolicy.Over(null!));
    }

    [Fact]
    public void Layers_WrapInTheirDecorators()
    {
        var inner = new RecordingPolicy(ExitCode.Failure);

        Assert.IsType<CheckedFailurePolicy>(FailurePolicyLayers.Checked.Wrap(inner));
        Assert.IsType<GuardedFailurePolicy>(FailurePolicyLayers.Guarded.Wrap(inner));
    }

    [Fact]
    public void Safe_PutsTheGuardOutermost() =>
        Assert.IsType<GuardedFailurePolicy>(FailurePolicyStack.Safe(new RecordingPolicy(ExitCode.Failure)));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => FailurePolicyStack.Safe(null!));

    [Fact]
    public void Safe_ChecksTheCodeTheInnerPolicyAnswers()
    {
        var safe = FailurePolicyStack.Safe(new RecordingPolicy(null));

        Assert.Throws<InvalidOperationException>(() => safe.Handle(new Exception()));
    }

    [Fact]
    public void FailureHandlingApplication_NowChecksItsPolicysAnswer()
    {
        var app = FailureHandlingApplication.Guard(new StubApp(() => throw new Exception("bad")), new RecordingPolicy(null));

        var doubled = Assert.Throws<DoubleFailureException>(app.Run);

        Assert.IsType<InvalidOperationException>(doubled.Handling);
    }

    [Fact]
    public void Checked_SaysWhichRequestAnsweredNothing()
    {
        var policy = CheckedFailurePolicy.Over(new RecordingPolicy(null));

        var first = Assert.Throws<InvalidOperationException>(() => policy.Handle(new IOException()));
        var second = Assert.Throws<InvalidOperationException>(() => policy.Handle(new IOException()));

        Assert.DoesNotContain("(request", first.Message);
        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
