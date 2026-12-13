using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Application.Delivery.Deliverers.Stacking;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// The production <see cref="IGreetingDelivererFactory"/>: builds the standard deliverer stack
/// (a plain deliverer, its receipts checked, its deliveries announced) through
/// <see cref="DelivererStack"/>. A stateless singleton, so the assembler is given an object that
/// makes deliverers instead of calling the stack directly.
/// </summary>
internal sealed class StandardGreetingDelivererFactory : IGreetingDelivererFactory
{
    /// <summary>The one instance; the factory holds no state.</summary>
    public static StandardGreetingDelivererFactory Instance { get; } = new();

    /// <summary>Creates the factory; use <see cref="Instance"/>.</summary>
    private StandardGreetingDelivererFactory()
    {
    }

    /// <inheritdoc />
    public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer) =>
        DelivererStack.For(writer, observer);
}
