using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// Creates the deliverers a delivery uses (the Abstract Factory pattern), so how a writer and an
/// observer become a deliverer is a replaceable choice rather than a static call the assembler
/// makes. The application-side counterpart of the output layer's writer and sink factories.
/// </summary>
internal interface IGreetingDelivererFactory
{
    /// <summary>Creates a deliverer that writes with a writer and tells an observer.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <param name="observer">Told of each delivery.</param>
    /// <returns>A deliverer over <paramref name="writer"/> that announces to <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer);
}
