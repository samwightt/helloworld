using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes.Policies.Decorators;

public class NonNullResultExitCodePolicyTests
{
    private sealed class LengthPolicy : IExitCodePolicy<string>
    {
        public int Calls { get; private set; }

        public ExitCode CodeFor(string result)
        {
            Calls++;
            return new ExitCode(result.Length);
        }
    }

    [Fact]
    public void CodeFor_DefersToTheWrappedPolicy()
    {
        var inner = new LengthPolicy();

        Assert.Equal(new ExitCode(3), NonNullResultExitCodePolicy<string>.Over(inner).CodeFor("abc"));
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void CodeFor_RejectsANullResultWithoutAskingTheWrappedPolicy()
    {
        var inner = new LengthPolicy();

        Assert.Throws<ArgumentNullException>(() => NonNullResultExitCodePolicy<string>.Over(inner).CodeFor(null!));
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public void Over_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => NonNullResultExitCodePolicy<string>.Over(null!));

    [Fact]
    public void DeliveryPolicy_IsBuiltFromTheFixedPolicyBehindTheCheck()
    {
        var policy = new DeliveryExitCodePolicy(new ExitCode(7));

        Assert.Equal(new ExitCode(7), policy.CodeFor(DeliveryReceipt.For(Halcyon.Domain.Greeting.HelloWorld)));
        Assert.Throws<ArgumentNullException>(() => policy.CodeFor(null!));
    }

    [Fact]
    public void CodeFor_NamesTheWrappedPolicyAndResultTypeWhenTheResultIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullResultExitCodePolicy<string>.Over(new LengthPolicy()).CodeFor(null!));

        Assert.Contains("LengthPolicy was asked for an exit code for a missing String result.", failure.Message);
    }
}
