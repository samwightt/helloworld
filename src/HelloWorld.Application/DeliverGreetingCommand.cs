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
        : this(new DeliveryPlan(source, writer, observer))
    {
    }

    /// <summary>Creates the command that carries out a delivery plan.</summary>
    /// <param name="plan">Where the greeting comes from, where it goes, and who is told.</param>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(DeliveryPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        _source = CheckedGreetingSource.Over(plan.Source);
        _deliverer = new GreetingDeliverer(plan.Writer, plan.Observer);
    }

    /// <inheritdoc />
    public DeliveryReceipt Execute() => _deliverer.DeliverNext(_source);
}
