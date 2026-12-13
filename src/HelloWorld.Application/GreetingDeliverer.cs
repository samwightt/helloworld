using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// Delivers one greeting that is already in hand: writes it and issues a receipt. The plain
/// delivery half of the delivery command, as an object of its own, so it needs no source and no
/// observer; anything that holds a greeting and a writer can use it, and decorators add the rest.
/// </summary>
internal sealed class GreetingDeliverer : IGreetingDeliverer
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

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the writer throws propagates; no receipt is issued.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        _writer.Write(greeting);
        return DeliveryReceipt.For(greeting);
    }
}
