using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Sources;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Application.Delivery.Pipeline.Running;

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

    /// <summary>Counts the draws and the empty ones, to say which draw came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    /// <summary>Creates a delivery that pulls from a source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    private PulledDelivery(IGreetingSource source) => _source = Argument.NotNull(source, typeof(PulledDelivery));

    /// <summary>Prepares a delivery that draws its greeting from a source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>A delivery that pulls from <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static PulledDelivery From(IGreetingSource source) => new(source);

    /// <summary>The breach of a source that supplies nothing when asked for the next greeting.</summary>

    /// <summary>Pulls the next greeting and delivers it: draws it, then hands it to the deliverer.</summary>
    /// <param name="deliverer">Delivers the greeting the source supplies.</param>
    /// <returns>The verified receipt <paramref name="deliverer"/> issues for the pulled greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The source supplied nothing, or the deliverer's receipt is missing or for another greeting.</exception>
    /// <exception cref="Exception">Whatever the source or the deliverer throws propagates; nothing is delivered if the source fails.</exception>
    public DeliveryReceipt Through(IGreetingDeliverer deliverer)
    {
        Argument.NotNull(deliverer, typeof(PulledDelivery));
        return Draw().HandTo(deliverer);
    }

    /// <summary>
    /// Takes the next greeting from the source and insists there is one, so a source that breaks
    /// its contract fails here, before any deliverer is involved.
    /// </summary>
    /// <returns>The drawn greeting, pending delivery.</returns>
    /// <exception cref="InvalidOperationException">The source supplied nothing.</exception>
    /// <exception cref="Exception">Whatever the source throws propagates.</exception>
    public DrawnGreeting Draw()
    {
        var draw = _ledger.Begin();
        var greeting = _source.Next();
        return DrawnGreeting.Of(greeting ?? throw NothingDrawn(draw).ToException());
    }

    /// <summary>Words the failure of a source that supplies no greeting to deliver, naming the source chain and where to look.</summary>
    /// <returns>The breach naming the whole chain of the source, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="draw">Which draw this was, counting from 1.</param>
    private Breach NothingDrawn(long draw) =>
        Breach.Of($"The source {Decorations.Describe(_source)} supplied no greeting to deliver. {Decorations.Blame(_source, "supplied nothing", "dropped the greeting")}{_ledger.Failed(draw)}");
}
