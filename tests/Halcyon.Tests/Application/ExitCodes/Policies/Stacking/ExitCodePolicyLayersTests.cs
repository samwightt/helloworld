using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Policies;

namespace Halcyon.Tests.Application.ExitCodes.Policies.Stacking;

public class ExitCodePolicyLayersTests
{
    private sealed class Policy(ExitCode? answer) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result) => answer!;
    }

    [Fact]
    public void Checked_WrapsInTheCheckedPolicy() =>
        Assert.IsType<CheckedExitCodePolicy<string>>(ExitCodePolicyLayers.Checked<string>().Wrap(new Policy(ExitCode.Success)));

    [Fact]
    public void Safe_PassesTheCodeThrough() =>
        Assert.Equal(new ExitCode(3), ExitCodePolicyStack.Safe<string>(new Policy(new ExitCode(3))).CodeFor("x"));

    [Fact]
    public void Safe_FailsWhenThePolicyAnswersNothing() =>
        Assert.Throws<InvalidOperationException>(() => ExitCodePolicyStack.Safe<string>(new Policy(null)).CodeFor("x"));

    [Fact]
    public void Safe_RejectsNull() => Assert.Throws<ArgumentNullException>(() => ExitCodePolicyStack.Safe<string>(null!));
}
