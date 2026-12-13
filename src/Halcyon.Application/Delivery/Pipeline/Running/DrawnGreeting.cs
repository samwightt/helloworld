using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Application.Delivery.Deliverers;

namespace Halcyon.Application.Delivery.Pipeline.Running;

/// <summary>
/// A greeting that has been drawn from a source and is waiting to be delivered (a value object
/// whose only way in is a greeting that exists). <see cref="PulledDelivery"/> used to hand the
/// loose greeting to a deliverer and verify the receipt itself, so the rule "a drawn greeting is
/// delivered once, and the receipt must be for it" lived inside the puller. Giving the drawn
/// greeting its own type puts that rule next to the thing it is about: the pending greeting knows
/// how to be handed over and how to vet what comes back.
/// </summary>
internal sealed class DrawnGreeting
{
    /// <summary>The greeting that was drawn and is to be delivered.</summary>
    private readonly Greeting _greeting;

    /// <summary>Records a greeting that has just been drawn.</summary>
    /// <param name="greeting">The greeting that was drawn.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    private DrawnGreeting(Greeting greeting) => _greeting = Argument.NotNull(greeting);

    /// <summary>Marks a greeting as drawn and pending delivery.</summary>
    /// <param name="greeting">The greeting that was drawn.</param>
    /// <returns>The pending greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static DrawnGreeting Of(Greeting greeting) => new(greeting);

    /// <summary>The greeting that was drawn.</summary>
    public Greeting Greeting => _greeting;

    /// <summary>Hands the greeting to a deliverer and accepts only a receipt that is for it.</summary>
    /// <param name="deliverer">Delivers the greeting.</param>
    /// <returns>The verified receipt for the drawn greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The receipt is missing or for a different greeting.</exception>
    /// <exception cref="Exception">Whatever the deliverer throws propagates.</exception>
    public DeliveryReceipt HandTo(IGreetingDeliverer deliverer)
    {
        return Accept(Issue(deliverer));
    }

    /// <summary>The delivering half of <see cref="HandTo"/>: gives the greeting to a deliverer, trusting nothing about what returns.</summary>
    /// <param name="deliverer">Delivers the greeting.</param>
    /// <returns>Whatever the deliverer returned, which may be missing if it broke its contract.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the deliverer throws propagates.</exception>
    public DeliveryReceipt? Issue(IGreetingDeliverer deliverer)
    {
        return Argument.NotNull(deliverer).Deliver(_greeting);
    }

    /// <summary>The vetting half of <see cref="HandTo"/>: accepts a receipt only if it exists and is for this greeting.</summary>
    /// <param name="receipt">The receipt a deliverer returned, if any.</param>
    /// <returns><paramref name="receipt"/>, now known to be for the drawn greeting.</returns>
    /// <exception cref="InvalidOperationException">The receipt is missing or for a different greeting.</exception>
    public DeliveryReceipt Accept(DeliveryReceipt? receipt)
    {
        return ReceiptVerifier.Expecting(_greeting).Verify(receipt);
    }
}
