using Halcyon.Domain;
using Halcyon.Domain.Patterns;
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

    /// <summary>The breach of a source that supplies nothing when asked for the next greeting.</summary>
    private static readonly Breach NothingDrawn = Breach.Of("The source supplied no greeting to deliver.");

    /// <summary>Pulls the next greeting and delivers it: draws it, hands it over, and vets the receipt.</summary>
    /// <param name="deliverer">Delivers the greeting the source supplies.</param>
    /// <returns>The receipt <paramref name="deliverer"/> issues for the pulled greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The source supplied nothing, or the deliverer's receipt is missing or for another greeting.</exception>
    /// <exception cref="Exception">Whatever the source or the deliverer throws propagates; nothing is delivered if the source fails.</exception>
    public DeliveryReceipt Through(IGreetingDeliverer deliverer)
    {
        Argument.NotNull(deliverer);
        var greeting = Draw();
        return HandOver(greeting, deliverer);
    }

    /// <summary>
    /// The first half of the step: takes the next greeting from the source and insists there is one,
    /// so a source that breaks its contract fails here, before any deliverer is involved.
    /// </summary>
    /// <returns>The greeting the source supplied.</returns>
    /// <exception cref="InvalidOperationException">The source supplied nothing.</exception>
    /// <exception cref="Exception">Whatever the source throws propagates.</exception>
    public Greeting Draw()
    {
        return NothingDrawn.Unless(_source.Next());
    }

    /// <summary>
    /// The second half of the step: hands a drawn greeting to a deliverer and accepts only a receipt
    /// that is for that greeting, so the pairing of "what was pulled" and "what was receipted" is
    /// settled where the pulling happens.
    /// </summary>
    /// <param name="greeting">The greeting that was drawn.</param>
    /// <param name="deliverer">Delivers the greeting.</param>
    /// <returns>The verified receipt for <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The receipt is missing or for a different greeting.</exception>
    public DeliveryReceipt HandOver(Greeting greeting, IGreetingDeliverer deliverer)
    {
        Argument.NotNull(greeting);
        var receipt = Argument.NotNull(deliverer).Deliver(greeting);
        return ReceiptVerifier.Expecting(greeting).Verify(receipt);
    }
}
