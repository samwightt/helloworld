using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>
/// Everything a greeting delivery needs, as one value (the Parameter Object pattern): where the
/// greeting comes from, where it is written, and who is told afterwards. The three used to travel
/// as loose arguments through every constructor and factory between the entry point and the
/// command, each re-validating them; bundled, they are validated once and can be passed, and
/// later extended, as a unit.
/// </summary>
internal sealed record DeliveryPlan
{
    /// <summary>Creates a plan from its three parts.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Writes the greeting.</param>
    /// <param name="observer">Told about the delivery once it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliveryPlan(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(observer);
        Source = source;
        Writer = writer;
        Observer = observer;
    }

    /// <summary>Supplies the greeting to deliver.</summary>
    public IGreetingSource Source { get; }

    /// <summary>Writes the greeting.</summary>
    public IGreetingWriter Writer { get; }

    /// <summary>Told about the delivery once it is written.</summary>
    public IDeliveryObserver Observer { get; }

    /// <summary>Plans a delivery that nobody observes.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Writes the greeting.</param>
    /// <returns>A plan with an observer-less (empty composite) observer.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static DeliveryPlan Of(IGreetingSource source, IGreetingWriter writer) =>
        new(source, writer, CompositeDeliveryObserver.Of());

    /// <summary>Copies the plan with a different observer, keeping its source and writer.</summary>
    /// <param name="observer">Told about the delivery once it is written.</param>
    /// <returns>A new plan; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public DeliveryPlan Observing(IDeliveryObserver observer) => new(Source, Writer, observer);

    /// <summary>
    /// Offers the plan's source with its contract enforced, so the plan, which knows what a delivery
    /// pulls greetings from, also knows that a source returning nothing must fail loudly before
    /// anything is written.
    /// </summary>
    /// <returns>A source that supplies the plan's greetings, or fails if the plan's source supplies none.</returns>
    public IGreetingSource CheckedSource() => CheckedGreetingSource.Over(Source);

    /// <summary>
    /// Creates the deliverer for the plan: its writer, with its observer told about each delivery.
    /// The plan owns the pairing of writer and observer, so the command no longer assembles it.
    /// </summary>
    /// <returns>A deliverer that writes to the plan's writer and notifies the plan's observer.</returns>
    public IGreetingDeliverer ToDeliverer() => ObservedGreetingDeliverer.Over(new GreetingDeliverer(Writer), Observer);

    /// <summary>Turns the plan into the command that carries it out.</summary>
    /// <returns>A command that delivers the plan's greeting, writes it and notifies its observer.</returns>
    public DeliverGreetingCommand ToCommand() => new(this);
}
