using HelloWorld.Domain;

namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IGreetingDeliverer"/> so the receipt it issues is checked against what
/// was asked of it: a receipt must exist and must be for the greeting that was delivered. Observers
/// and exit code policies take a receipt as proof of a delivery, so a deliverer that issues none,
/// or one for some other greeting, fails right where it happened instead of letting a wrong
/// "delivered" be announced downstream.
/// </summary>
internal sealed class ReceiptCheckedDeliverer : GreetingDelivererDecorator
{
    /// <summary>The breach of a deliverer that issues no receipt.</summary>
    private static readonly Breach NoReceipt = Breach.Of("The deliverer issued no receipt.");

    /// <summary>The breach of a deliverer whose receipt is for a different greeting.</summary>
    private static readonly Breach WrongReceipt = Breach.Of("The deliverer issued a receipt for a different greeting than it delivered.");

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The deliverer to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private ReceiptCheckedDeliverer(IGreetingDeliverer inner) : base(inner)
    {
    }

    /// <summary>Wraps a deliverer so its receipts are checked.</summary>
    /// <param name="deliverer">The deliverer to check.</param>
    /// <returns>A deliverer that delivers through <paramref name="deliverer"/> and verifies the receipt it issues.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    public static ReceiptCheckedDeliverer Over(IGreetingDeliverer deliverer) => new(deliverer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped deliverer issued no receipt, or one for a different greeting.</exception>
    protected override DeliveryReceipt Review(Greeting greeting, DeliveryReceipt? receipt)
    {
        var issued = NoReceipt.Unless(receipt);
        return issued.IsFor(greeting) ? issued : throw new InvalidOperationException(WrongReceipt.Message);
    }
}
