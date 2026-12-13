using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns;

namespace Halcyon.Application.Delivery.Observation;

/// <summary>
/// A delivery observer that tells several observers about each delivery, in order (the Composite
/// pattern), so a deliverer or command holds a single <see cref="IDeliveryObserver"/> however many
/// listeners there are.
/// </summary>
internal sealed class CompositeDeliveryObserver : Composite<CompositeDeliveryObserver, IDeliveryObserver>, IDeliveryObserver
{
    /// <summary>Creates a composite over a fanout of observers.</summary>
    /// <param name="observers">The observers to tell.</param>
    private CompositeDeliveryObserver(Fanout<IDeliveryObserver> observers) : base(observers)
    {
    }

    /// <inheritdoc />
    protected override CompositeDeliveryObserver Create(Fanout<IDeliveryObserver> members) => new(members);

    /// <summary>Combines observers into one that tells each of them in order.</summary>
    /// <param name="observers">The observers to tell; may be empty.</param>
    /// <returns>A composite over a copy of <paramref name="observers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observers"/> or one of its elements is <see langword="null"/>.</exception>
    public static CompositeDeliveryObserver Of(params IDeliveryObserver[] observers) => new(Fanout<IDeliveryObserver>.Of(observers));

    /// <summary>
    /// Makes a composite whose only observer is the one given, the shape the default starts from:
    /// later observers are added with <c>Then</c>. The counterpart of the greeting writer
    /// composite's <c>Over</c>, so "a composite of this one" is spelled the same everywhere.
    /// </summary>
    /// <param name="observer">The first, and so far only, observer.</param>
    /// <returns>A composite that tells <paramref name="observer"/> about each delivery.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static CompositeDeliveryObserver Over(IDeliveryObserver observer) => Of().Then(observer);

    /// <summary>
    /// The default observer when nobody has asked to hear about deliveries: a composite that
    /// already holds the do-nothing observer, so it can later be extended with <c>Then</c> like any
    /// other composite. Names the default once instead of each caller spelling it out.
    /// </summary>
    /// <returns>A composite of just <see cref="NullDeliveryObserver.Instance"/>.</returns>
    public static CompositeDeliveryObserver Silent() => Over(NullDeliveryObserver.Instance);

    /// <inheritdoc />
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        Broadcast(receipt, static (observer, delivered) => observer.Delivered(delivered));
    }
}
