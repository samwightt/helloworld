using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Policies;

namespace Halcyon.Tests.Application.ExitCodes.Policies.Stacking;

public class ExitCodePolicyStackTests
{
    private sealed class FixedPolicy(ExitCode? code) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => code!;
    }

    [Fact]
    public void Safe_AnswersWithTheWrappedPoliciesCode() =>
        Assert.Equal(ExitCode.Success, ExitCodePolicyStack.Safe<string>(new FixedPolicy(ExitCode.Success)).CodeFor("x"));

    [Fact]
    public void Safe_FailsWhereAPolicyAnswersNothing() =>
        Assert.Throws<InvalidOperationException>(() => ExitCodePolicyStack.Safe<string>(new FixedPolicy(null)).CodeFor("x"));

    [Fact]
    public void Safe_WhenAlreadySafe_ReturnsTheSamePolicy()
    {
        var once = ExitCodePolicyStack.Safe<string>(new FixedPolicy(ExitCode.Failure));

        Assert.Same(once, ExitCodePolicyStack.Safe(once));
    }

    [Fact]
    public void Safe_ForDifferentResultTypes_KeepsTheirLayersApart()
    {
        var text = ExitCodePolicyStack.Safe<string>(new FixedPolicy(ExitCode.Success));
        var numbers = ExitCodePolicyStack.Safe<int>(new NumberPolicy());

        Assert.Equal(ExitCode.Success, text.CodeFor("x"));
        Assert.Equal(ExitCode.Failure, numbers.CodeFor(1));
    }

    private sealed class NumberPolicy : IExitCodePolicy<int>
    {
        public ExitCode CodeFor(int result) => ExitCode.Failure;
    }

    [Fact]
    public void Safe_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => ExitCodePolicyStack.Safe<string>(null!));
}
