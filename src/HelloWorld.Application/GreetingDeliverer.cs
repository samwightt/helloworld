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

    /// <summary>Told about each delivery once it has been written.</summary>
    private readonly IDeliveryObserver _observer;

    /// <summary>Creates a deliverer over a writer that nobody observes.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public GreetingDeliverer(IGreetingWriter writer) : this(writer, NullDeliveryObserver.Instance)
    {
    }

    /// <summary>Creates a deliverer over a writer whose deliveries an observer is told about.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingDeliverer(IGreetingWriter writer, IDeliveryObserver observer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(observer);
        _writer = writer;
        _observer = observer;
    }

    /// <summary>Copies the deliverer with a different observer, keeping its writer.</summary>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <returns>A new deliverer over the same writer; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public GreetingDeliverer Observing(IDeliveryObserver observer) => new(_writer, observer);

    /// <summary>Writes the greeting and issues a receipt for it.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <returns>A receipt for the greeting that was written.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the writer throws propagates; no receipt is issued and the observer is not told.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _writer.Write(greeting);
        var receipt = DeliveryReceipt.For(greeting);
        _observer.Delivered(receipt);
        return receipt;
    }

    /// <summary>
    /// Pulls the next greeting from a source and delivers it: the whole "obtain, then deliver"
    /// step as one operation of the deliverer, so a command only has to say where greetings come from.
    /// </summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <returns>A receipt for the greeting that was supplied and written.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the source or the writer throws propagates; nothing is written if the source fails.</exception>
    public DeliveryReceipt DeliverNext(IGreetingSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return Deliver(source.Next());
    }
}
