using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Output;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Pipeline.Plans;

/// <summary>
/// Where a delivery goes and who is told of it: the writer that writes each greeting and the
/// observer that hears of each delivery (a parameter object, a value object). The two always
/// travel together and are always handed to a deliverer factory together, so naming the pair lets
/// the assembler ask the target for its deliverer instead of pulling the two parts out of a plan
/// and passing them on.
/// </summary>
internal sealed record DeliveryTarget
{
    /// <summary>Creates a target from its two parts.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <param name="observer">Told of each delivery.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private DeliveryTarget(IGreetingWriter writer, IDeliveryObserver observer)
    {
        Writer = writer ?? throw new ArgumentNullException(nameof(writer), "A delivery target needs a writer to write the greeting with.");
        Observer = observer ?? throw new ArgumentNullException(nameof(observer), "A delivery target needs an observer to tell about the delivery.");
    }

    /// <summary>Writes each greeting delivered.</summary>
    public IGreetingWriter Writer { get; }

    /// <summary>Told of each delivery.</summary>
    public IDeliveryObserver Observer { get; }

    /// <summary>Names the writer and observer of a delivery as one target.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <param name="observer">Told of each delivery.</param>
    /// <returns>The target of <paramref name="writer"/> and <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static DeliveryTarget Of(IGreetingWriter writer, IDeliveryObserver observer) => new(writer, observer);

    /// <summary>Copies the target with a different observer, keeping its writer.</summary>
    /// <param name="observer">Told of each delivery.</param>
    /// <returns>A new target; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public DeliveryTarget Observing(IDeliveryObserver observer) => Of(Writer, observer);

    /// <summary>Has a factory make the deliverer for this target.</summary>
    /// <param name="deliverers">Makes a deliverer from a writer and an observer.</param>
    /// <returns>The deliverer <paramref name="deliverers"/> creates for this target's writer and observer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverers"/> is <see langword="null"/>.</exception>
    public IGreetingDeliverer DelivererFrom(IGreetingDelivererFactory deliverers)
    {
        if (deliverers is null)
        {
            throw new ArgumentNullException(nameof(deliverers), $"There is no deliverer factory to build a deliverer for the {TypeNames.Of(Writer)} target.");
        }

        return deliverers.Create(Writer, Observer);
    }
}
