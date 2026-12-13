using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// Delivers one greeting that is already in hand: writes it and issues a receipt. The delivery
/// half of the delivery command, as an object of its own, so it needs no source and can be
/// reused by anything that holds a greeting and a writer.
/// </summary>
internal sealed class GreetingDeliverer
{
    /// <summary>Writes each greeting delivered.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates a deliverer over a writer.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public GreetingDeliverer(IGreetingWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        _writer = writer;
    }

    /// <summary>Writes the greeting and issues a receipt for it.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <returns>A receipt for the greeting that was written.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the writer throws propagates and no receipt is issued.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _writer.Write(greeting);
        return DeliveryReceipt.For(greeting);
    }
}
