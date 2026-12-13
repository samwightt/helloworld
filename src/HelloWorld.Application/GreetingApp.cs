using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Application;

/// <summary>Delivers whatever greeting its source supplies using its writer, then reports success.</summary>
internal sealed class GreetingApp : CommandApplication<DeliveryReceipt>
{
    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer)
        : this(DeliveryPlan.Of(source, writer).Observing(CompositeDeliveryObserver.Of().Then(NullDeliveryObserver.Instance)))
    {
    }

    /// <summary>Creates the app from its collaborators and an observer of its deliveries.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer)
        : this(new DeliveryPlan(source, writer, observer))
    {
    }

    /// <summary>Creates the app that carries out a delivery plan.</summary>
    /// <param name="plan">Where the greeting comes from, where it goes, and who is told.</param>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public GreetingApp(DeliveryPlan plan)
        : base(Require(plan).ToCommand(), new DeliveryExitCodePolicy())
    {
    }

    /// <summary>Rejects a missing plan before the base constructor needs it.</summary>
    /// <param name="plan">The plan to check.</param>
    /// <returns><paramref name="plan"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    private static DeliveryPlan Require(DeliveryPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return plan;
    }

    /// <summary>
    /// Creates the application that delivers a source's greeting to a writer, named for what it
    /// does so callers outside the Application project say "delivering X to Y" rather than
    /// constructing the class.
    /// </summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <returns>A new application over <paramref name="source"/> and <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingApp Delivering(IGreetingSource source, IGreetingWriter writer) => new(source, writer);

    /// <summary>Creates the application that delivers a source's greeting to a writer and tells an observer about the delivery.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <returns>A new application over the three collaborators.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static GreetingApp Delivering(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer) =>
        new(source, writer, observer);
}
