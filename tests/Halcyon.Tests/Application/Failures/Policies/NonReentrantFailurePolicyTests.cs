using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures.Policies;
using Halcyon.Application.Failures.Stacking;

namespace Halcyon.Tests.Application.Failures.Policies;

public class NonReentrantFailurePolicyTests
{
    private sealed class FuncPolicy(Func<Exception, ExitCode> work) : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => work(failure);
    }

    [Fact]
    public void Handle_ForwardsSequentialFailures()
    {
        var policy = NonReentrantFailurePolicy.Over(new FuncPolicy(_ => ExitCode.Failure));

        Assert.Equal(ExitCode.Failure, policy.Handle(new Exception("a")));
        Assert.Equal(ExitCode.Failure, policy.Handle(new Exception("b")));
    }

    [Fact]
    public void Handle_WhenHandlingHandlesAgain_NamesTheLoop()
    {
        NonReentrantFailurePolicy? policy = null;
        policy = NonReentrantFailurePolicy.Over(new FuncPolicy(e => policy!.Handle(e)));

        var ex = Assert.Throws<InvalidOperationException>(() => policy.Handle(new Exception("x")));

        Assert.Contains("already handling one", ex.Message);
    }

    [Fact]
    public void Handle_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var policy = NonReentrantFailurePolicy.Over(new FuncPolicy(_ => fail ? throw new IOException("x") : ExitCode.Success));

        Assert.Throws<IOException>(() => policy.Handle(new Exception("1")));
        fail = false;

        Assert.Equal(ExitCode.Success, policy.Handle(new Exception("2")));
    }

    [Fact]
    public void Stack_Safe_IsIdempotent_AndStillRejectsAMissingFailure()
    {
        var once = FailurePolicyStack.Safe(new FuncPolicy(_ => ExitCode.Failure));

        Assert.Same(once, FailurePolicyStack.Safe(once));
        Assert.Throws<ArgumentNullException>(() => once.Handle(null!));
    }

    [Fact]
    public void Over_RejectsNullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantFailurePolicy.Over(null!));
}
