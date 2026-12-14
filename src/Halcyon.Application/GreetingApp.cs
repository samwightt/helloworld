using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Output;
using Halcyon.Application.Commands;
using Halcyon.Application.Delivery;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Pipeline;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application;

/// <summary>Delivers whatever greeting its source supplies using its writer, then reports success.</summary>
internal sealed class GreetingApp : CommandApplication<DeliveryReceipt>
{
    /// <summary>Creates the app from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingApp(IGreetingSource source, IGreetingWriter writer)
        : this(DeliveryPlan.Silently(source, writer))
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
        : base(Planned(plan).ToCommand(), new DeliveryExitCodePolicy())
    {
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

    /// <summary>Creates the application that carries out a delivery plan.</summary>
    /// <param name="plan">Where the greeting comes from, where it is written, and who is told.</param>
    /// <returns>A new application over <paramref name="plan"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public static GreetingApp Delivering(DeliveryPlan plan) => new(plan);

    /// <summary>Insists a delivery plan was given, saying what the application is without one.</summary>
    /// <param name="plan">The plan the application is to carry out.</param>
    /// <returns><paramref name="plan"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>; the message says a greeting application has nothing to deliver without it.</exception>
    private static DeliveryPlan Planned(DeliveryPlan? plan) =>
        plan ?? throw new ArgumentNullException(nameof(plan), "A greeting application has nothing to deliver without a delivery plan.");
}
