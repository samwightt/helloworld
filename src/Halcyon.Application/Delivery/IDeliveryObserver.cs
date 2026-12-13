namespace Halcyon.Application.Delivery;

/// <summary>Told about each delivery after it has happened (the Observer pattern), so logging, metrics or auditing can listen without the deliverer knowing about them.</summary>
internal interface IDeliveryObserver
{
    /// <summary>Called after a greeting has been written.</summary>
    /// <param name="receipt">The receipt for the delivered greeting.</param>
    void Delivered(DeliveryReceipt receipt);

    /// <summary>
    /// Tells this observer of a delivery and hands the receipt back, so announcing is a step that
    /// can sit inside a chain and is written once for every kind of observer instead of each caller
    /// pairing "tell" with "return the receipt".
    /// </summary>
    /// <param name="receipt">The receipt for the delivered greeting.</param>
    /// <returns><paramref name="receipt"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the observer throws propagates.</exception>
    DeliveryReceipt Announce(DeliveryReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        Delivered(receipt);
        return receipt;
    }
}
