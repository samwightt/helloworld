using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Application.Delivery.Pipeline;

namespace Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Something that delivers greetings and issues a receipt for each. The seam between "what a
/// delivery command needs" and "how delivering is done", so the plain write-and-receipt deliverer
/// and the decorators that add to it (telling observers, say) are interchangeable.
/// </summary>
internal interface IGreetingDeliverer
{
    /// <summary>Delivers a greeting that is already in hand.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <returns>A receipt for the greeting that was delivered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the delivery throws propagates; no receipt is issued.</exception>
    DeliveryReceipt Deliver(Greeting greeting);

    /// <summary>
    /// Pulls the next greeting from a source and delivers it: the whole "obtain, then deliver"
    /// step, written once for every kind of deliverer.
    /// </summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>A receipt for the greeting that was supplied and delivered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the source or the delivery throws propagates; nothing is delivered if the source fails.</exception>
    DeliveryReceipt DeliverNext(IGreetingSource source)
        => PulledDelivery.From(source).Through(this);
}
