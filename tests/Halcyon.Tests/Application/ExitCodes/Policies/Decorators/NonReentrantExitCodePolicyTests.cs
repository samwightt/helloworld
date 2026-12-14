using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Policies;

namespace Halcyon.Tests.Application.ExitCodes.Policies.Decorators;

public class NonReentrantExitCodePolicyTests
{
    private sealed class FuncPolicy(Func<string, ExitCode> work) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => work(result);
    }

    [Fact]
    public void CodeFor_ServesSequentialRequests()
    {
        var policy = NonReentrantExitCodePolicy<string>.Over(new FuncPolicy(_ => ExitCode.Success));

        Assert.Equal(ExitCode.Success, policy.CodeFor("a"));
        Assert.Equal(ExitCode.Success, policy.CodeFor("b"));
    }

    [Fact]
    public void CodeFor_WhenDecidingAsksAgain_NamesTheLoop()
    {
        NonReentrantExitCodePolicy<string>? policy = null;
        policy = NonReentrantExitCodePolicy<string>.Over(new FuncPolicy(r => policy!.CodeFor(r)));

        var ex = Assert.Throws<InvalidOperationException>(() => policy.CodeFor("x"));

        Assert.Contains("already deciding one", ex.Message);
    }

    [Fact]
    public void CodeFor_ReleasesTheGuardAfterAFailure()
    {
        var fail = true;
        var policy = NonReentrantExitCodePolicy<string>.Over(new FuncPolicy(_ => fail ? throw new IOException("x") : ExitCode.Failure));

        Assert.Throws<IOException>(() => policy.CodeFor("a"));
        fail = false;

        Assert.Equal(ExitCode.Failure, policy.CodeFor("a"));
    }

    [Fact]
    public void Layer_WrapsInTheReentryGuard() =>
        Assert.IsType<NonReentrantExitCodePolicy<string>>(
            ExitCodePolicyLayers.NonReentrant<string>().Wrap(new FuncPolicy(_ => ExitCode.Success)));

    [Fact]
    public void Over_RejectsNullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => NonReentrantExitCodePolicy<string>.Over(null!));
}
