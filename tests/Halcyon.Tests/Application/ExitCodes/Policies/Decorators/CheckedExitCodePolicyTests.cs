using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes.Policies.Decorators;

public class CheckedExitCodePolicyTests
{
    private sealed class Policy(ExitCode? code) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => code!;
    }

    [Fact]
    public void CodeFor_ReturnsTheCodeThePolicyAnswers() =>
        Assert.Equal(new ExitCode(4), CheckedExitCodePolicy<string>.Over(new Policy(new ExitCode(4))).CodeFor("x"));

    [Fact]
    public void CodeFor_FailsWhenThePolicyAnswersNoCode()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedExitCodePolicy<string>.Over(new Policy(null)).CodeFor("x"));

        Assert.Contains("The exit code policy Policy answered no exit code for a String result. It answered nothing itself.", failure.Message);
    }

    [Fact]
    public void Over_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => CheckedExitCodePolicy<string>.Over(null!));

    [Fact]
    public void Stack_Safe_ChecksTheAnsweredCode()
    {
        Assert.Equal(ExitCode.Success, ExitCodePolicyStack.Safe<string>(new Policy(ExitCode.Success)).CodeFor("x"));
        Assert.Throws<InvalidOperationException>(() => ExitCodePolicyStack.Safe<string>(new Policy(null)).CodeFor("x"));
    }

    [Fact]
    public void Stack_Safe_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => ExitCodePolicyStack.Safe<string>(null!));

    [Fact]
    public void Stack_Safe_PutsTheReentryGuardOutsideTheCheck() =>
        Assert.IsType<NonReentrantExitCodePolicy<string>>(ExitCodePolicyStack.Safe<string>(new Policy(ExitCode.Success)));

    [Fact]
    public void CodeFor_SaysWhichRequestAnsweredNothing()
    {
        var policy = CheckedExitCodePolicy<string>.Over(new Policy(null));

        Assert.Throws<InvalidOperationException>(() => policy.CodeFor("x"));
        var second = Assert.Throws<InvalidOperationException>(() => policy.CodeFor("x"));

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
