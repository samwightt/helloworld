using Halcyon.Application.Delivery.Receipts;
namespace Halcyon.Application.Delivery.Observation;

/// <summary>
/// The delivery observer that observes nothing (the Null Object): the default for a deliverer, so
/// the deliverer always has an observer to call and never branches on "is anyone listening?".
/// </summary>
internal sealed class NullDeliveryObserver : IDeliveryObserver
{
    /// <summary>The one instance; it has no state.</summary>
    public static NullDeliveryObserver Instance { get; } = new();

    /// <summary>Creates the observer; private so <see cref="Instance"/> is the only one.</summary>
    private NullDeliveryObserver()
    {
    }

    /// <inheritdoc />
    public void Delivered(DeliveryReceipt receipt)
    {
    }
}
