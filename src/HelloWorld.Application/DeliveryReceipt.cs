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

    /// <summary>The greeting that was delivered.</summary>
    public Greeting Greeting { get; }
}
