using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests.Application.ExitCodes.Policies.Decorators;

public class ExitCodePolicyDecoratorTests
{
    private sealed class JournalPolicy(List<string> journal, ExitCode code) : IExitCodePolicy<string>
    {
        public ExitCode CodeFor(string result)
        {
            journal.Add("asked:" + result);
            return code;
        }
    }

    private sealed class PassThrough(IExitCodePolicy<string> inner) : ExitCodePolicyDecorator<string>(inner);

    private sealed class Shouting(IExitCodePolicy<string> inner, List<string> journal) : ExitCodePolicyDecorator<string>(inner)
    {
        protected override string Vet(string result)
        {
            journal.Add("vetted:" + result);
            return result.ToUpperInvariant();
        }
    }

    private sealed class Refusing(IExitCodePolicy<string> inner) : ExitCodePolicyDecorator<string>(inner)
    {
        protected override string Vet(string result) => throw new InvalidOperationException("refused");
    }

    [Fact]
    public void CodeFor_DefaultsToAskingTheWrappedPolicyAboutTheResultAsIs()
    {
        var journal = new List<string>();

        var code = new PassThrough(new JournalPolicy(journal, ExitCode.Failure)).CodeFor("done");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal(["asked:done"], journal);
    }

    [Fact]
    public void CodeFor_VetsBeforeAskingAndAsksAboutWhatVetReturned()
    {
        var journal = new List<string>();

        new Shouting(new JournalPolicy(journal, ExitCode.Success), journal).CodeFor("done");

        Assert.Equal(["vetted:done", "asked:DONE"], journal);
    }

    [Fact]
    public void CodeFor_DoesNotAskTheWrappedPolicyWhenVetRefuses()
    {
        var journal = new List<string>();

        Assert.Throws<InvalidOperationException>(() => new Refusing(new JournalPolicy(journal, ExitCode.Success)).CodeFor("done"));
        Assert.Empty(journal);
    }

    [Fact]
    public void Constructor_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => new PassThrough(null!));

    [Fact]
    public void DeliveryPolicy_IsTheNonNullPolicyStandingInForItsInner()
    {
        var policy = new DeliveryExitCodePolicy(ExitCode.Of(7));

        Assert.Equal(ExitCode.Of(7), policy.CodeFor(DeliveryReceipt.For(Halcyon.Domain.Greeting.HelloWorld)));
        Assert.Throws<ArgumentNullException>(() => policy.CodeFor(null!));
    }
}
