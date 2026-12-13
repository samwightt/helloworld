using HelloWorld.Domain;

namespace HelloWorld.Application;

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

    /// <inheritdoc />
    /// <exception cref="Exception">A failing observer's exception propagates and later observers are not told.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        Members.Each(receipt, static (observer, delivered) => observer.Delivered(delivered));
    }
}
