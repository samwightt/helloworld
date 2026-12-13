using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Assembles the production deliverer in one place: the base deliverer that writes and issues a
/// receipt, checked so the receipt is for what was delivered, wrapped by the decorator that announces each delivery to observers. Which layers
/// exist and in what order is this class's whole job, so <see cref="DeliveryPlan"/> can stay a
/// description of a delivery and new layers (auditing, timing) are added here and nowhere else,
/// as <c>LineSinkStack</c> does for sinks.
/// </summary>
internal static class DelivererStack
{
    /// <summary>Builds the standard deliverer stack.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <param name="observer">Told about each delivery once it has been written.</param>
    /// <returns>An observing deliverer over a receipt-checked deliverer over a plain one that writes to <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IGreetingDeliverer For(IGreetingWriter writer, IDeliveryObserver observer)
    {
        var plain = GreetingDeliverer.Writing(writer);
        var checkedReceipts = ReceiptCheckedDeliverer.Over(plain);
        return ObservedGreetingDeliverer.Over(checkedReceipts, observer);
    }
}
