using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Application.Delivery.Receipts;
namespace Halcyon.Application.Delivery.Observation;

/// <summary>
/// The act of telling an observer about one delivery, as an object (a command-like value): the
/// receipt to announce, and the one operation of making it known. The "tell, then hand the receipt
/// back" step used to be a default method on <see cref="IDeliveryObserver"/>, so an interface
/// carried behaviour; here the behaviour has a home of its own, the interface can go back to
/// declaring what observers do, and the step can be tested without an observer implementation
/// that happens to inherit it.
/// </summary>
internal sealed class DeliveryAnnouncement
{
    /// <summary>The receipt being announced.</summary>
    private readonly DeliveryReceipt _receipt;

    /// <summary>Creates an announcement of one receipt.</summary>
    /// <param name="receipt">The receipt to announce.</param>
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    private DeliveryAnnouncement(DeliveryReceipt receipt)
    {
        _receipt = receipt ?? throw new ArgumentNullException(nameof(receipt), "A delivery announcement needs the receipt it announces.");
    }

    /// <summary>Prepares the announcement of a receipt.</summary>
    /// <param name="receipt">The receipt to announce.</param>
    /// <returns>An announcement of <paramref name="receipt"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    public static DeliveryAnnouncement Of(DeliveryReceipt receipt) => new(receipt);

    /// <summary>Tells an observer about the delivery and hands the receipt back.</summary>
    /// <param name="observer">Told that the receipt's greeting was delivered.</param>
    /// <returns>The announced receipt, unchanged, so the call can sit inside a chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the observer throws propagates.</exception>
    public DeliveryReceipt MadeTo(IDeliveryObserver observer)
    {
        if (observer is null)
        {
            throw Absence.Cannot($"The {_receipt.Describe()}", "be announced to", "observer", nameof(observer));
        }

        observer.Delivered(_receipt);
        return _receipt;
    }
}
