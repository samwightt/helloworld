using Halcyon.Domain.Sources;

namespace Halcyon.Application.Delivery;

/// <summary>
/// The act of taking the next greeting from a source and handing it to a deliverer, as an object
/// (the same step <see cref="IGreetingDeliverer.DeliverNext"/> performs). It used to be a default
/// method body on the deliverer interface, so the interface knew about sources and carried
/// behaviour. Here the pulling step has a home of its own: it names which source is being drawn
/// from, can be tested without a deliverer implementation, and the interface only has to hand the
/// work over.
/// </summary>
internal sealed class PulledDelivery
{
    /// <summary>Supplies the greeting to deliver.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Creates a delivery that pulls from a source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    private PulledDelivery(IGreetingSource source) => _source = Argument.NotNull(source);

    /// <summary>Prepares a delivery that draws its greeting from a source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>A delivery that pulls from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static PulledDelivery From(IGreetingSource source) => new(source);

    /// <summary>Pulls the next greeting and delivers it.</summary>
    /// <param name="deliverer">Delivers the greeting the source supplies.</param>
    /// <returns>The receipt <paramref name="deliverer"/> issues for the pulled greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the source or the deliverer throws propagates; nothing is delivered if the source fails.</exception>
    public DeliveryReceipt Through(IGreetingDeliverer deliverer) =>
        Argument.NotNull(deliverer).Deliver(_source.Next());
}
