using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Sources;
using Halcyon.Application.Delivery.Deliverers;

namespace Halcyon.Application.Delivery.Pipeline.Running;

/// <summary>
/// A delivery made ready to run: the source greetings come from, already contract-checked, joined
/// to the deliverer that writes and announces them. Where <see cref="DeliveryPlan"/> is the data
/// describing a delivery (what to read, where to write, who to tell), the pipeline is its
/// assembled, runnable form, so describing a delivery and carrying it out are separate concerns
/// that can change, and be tested, apart.
/// </summary>
internal sealed class DeliveryPipeline
{
    /// <summary>Supplies the greeting to deliver; already checked to never supply nothing.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting the source supplies.</summary>
    private readonly IGreetingDeliverer _deliverer;

    /// <summary>Creates a pipeline from its two stages.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="deliverer">Delivers the greeting the source supplies.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private DeliveryPipeline(IGreetingSource source, IGreetingDeliverer deliverer)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source), "A delivery pipeline needs a source to draw greetings from.");
        _deliverer = deliverer ?? throw new ArgumentNullException(nameof(deliverer), $"A delivery pipeline over {TypeNames.Of(source)} needs a deliverer to hand greetings to.");
    }

    /// <summary>Joins a source to a deliverer.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="deliverer">Delivers the greeting the source supplies.</param>
    /// <returns>A pipeline that pulls from <paramref name="source"/> and delivers through <paramref name="deliverer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static DeliveryPipeline Of(IGreetingSource source, IGreetingDeliverer deliverer) => new(source, deliverer);

    /// <summary>Runs the pipeline once: pulls the next greeting and delivers it.</summary>
    /// <returns>A receipt for the greeting that was supplied and delivered.</returns>
    /// <exception cref="Exception">Whatever the source or the deliverer throws propagates; nothing is delivered if the source fails.</exception>
    public DeliveryReceipt Run() => _deliverer.DeliverNext(_source);
}
