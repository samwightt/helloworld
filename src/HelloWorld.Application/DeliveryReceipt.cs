using HelloWorld.Domain;

namespace HelloWorld.Application;

/// <summary>
/// The record that a greeting was delivered (a value object): what a delivery command hands back
/// instead of the bare greeting, so "this was delivered" is a fact with its own type that exit
/// code policies and observers can later inspect.
/// </summary>
internal sealed record DeliveryReceipt
{
    /// <summary>Creates a receipt for a delivered greeting.</summary>
    /// <param name="greeting">The greeting that was delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public DeliveryReceipt(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        Greeting = greeting;
    }

    /// <summary>Issues the receipt for a greeting that has just been delivered.</summary>
    /// <param name="greeting">The greeting that was delivered.</param>
    /// <returns>A receipt recording <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static DeliveryReceipt For(Greeting greeting) => new(greeting);

    /// <summary>
    /// Tells an observer that this delivery happened, and hands the receipt back so the call can sit
    /// inside a chain. The receipt is the fact being announced, so it, not each deliverer, knows how
    /// to present itself to an observer.
    /// </summary>
    /// <param name="observer">Told that this receipt's greeting was delivered.</param>
    /// <returns>This receipt, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the observer throws propagates.</exception>
    public DeliveryReceipt AnnouncedTo(IDeliveryObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        observer.Delivered(this);
        return this;
    }

    /// <summary>
    /// Answers whether this receipt records the delivery of a given greeting, so callers ask the
    /// receipt instead of reaching into <see cref="Greeting"/> and comparing it themselves, and
    /// the meaning of "the same greeting" is decided in one place.
    /// </summary>
    /// <param name="greeting">The greeting that was meant to be delivered.</param>
    /// <returns><see langword="true"/> if the receipt is for a greeting equal to <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public bool IsFor(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return Greeting.Equals(greeting);
    }

    /// <summary>The greeting that was delivered.</summary>
    public Greeting Greeting { get; }
}
