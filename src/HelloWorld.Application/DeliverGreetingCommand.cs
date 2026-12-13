using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// The single unit of work the application performs: take the next greeting from a source and
/// hand it to a writer (the Command pattern). Keeping it apart from <see cref="GreetingApp"/>
/// separates "what is done" from "how the process reports the outcome of doing it".
/// </summary>
internal sealed class DeliverGreetingCommand : ICommand<DeliveryReceipt>
{
    /// <summary>Supplies the greeting to deliver.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Delivers the greeting once it has been supplied.</summary>
    private readonly GreetingDeliverer _deliverer;

    /// <summary>Creates the command from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(IGreetingSource source, IGreetingWriter writer)
        : this(source, writer, CompositeDeliveryObserver.Of())
    {
    }

    /// <summary>Creates the command from its collaborators and an observer of its deliveries.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer)
    {
        _source = CheckedGreetingSource.Over(source);
        _deliverer = new GreetingDeliverer(writer).Observing(observer);
    }

    /// <inheritdoc />
    public DeliveryReceipt Execute() => Deliver(_source.Next());

    /// <summary>
    /// Writes a greeting that is already in hand, separating "obtain the greeting" (the source)
    /// from "deliver it" (the writer and the receipt) so delivery can be used and tested alone.
    /// </summary>
    /// <param name="greeting">The greeting to write.</param>
    /// <returns>A receipt for the greeting that was written.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public DeliveryReceipt Deliver(Greeting greeting) => _deliverer.Deliver(greeting);
}
