using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.ExitCodes.Policies.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Rules;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain.Patterns.Rules;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>
/// The exit code policy for a delivery: a receipt exists only because the greeting was written,
/// so any receipt means success. Deriving the code from the receipt, rather than hard-coding it
/// in the application, ties "the process succeeded" to the fact that a delivery happened.
/// </summary>
internal sealed class DeliveryExitCodePolicy : ExitCodePolicyDecorator<DeliveryReceipt>
{
    /// <summary>What makes a receipt proof of delivery: it names the greeting that was written.</summary>
    private static readonly Specification<DeliveryReceipt> NamesItsGreeting =
        Specification<DeliveryReceipt>.Where("names its greeting", static receipt => receipt.Greeting is not null);

    /// <summary>Creates the policy reporting <see cref="ExitCode.Success"/> for a delivery.</summary>
    public DeliveryExitCodePolicy() : this(ExitCode.Success)
    {
    }

    /// <summary>Creates a policy reporting the given code for a delivery.</summary>
    /// <param name="delivered">The exit code reported when a greeting was delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="delivered"/> is <see langword="null"/>.</exception>
    public DeliveryExitCodePolicy(ExitCode delivered)
        : base(NonNullResultExitCodePolicy<DeliveryReceipt>.Over(
            RuledExitCodePolicy<DeliveryReceipt>.Of([ExitCodeRules.When(NamesItsGreeting, delivered)])))
    {
    }
}
