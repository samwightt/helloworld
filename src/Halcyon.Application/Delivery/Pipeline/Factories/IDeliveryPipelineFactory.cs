using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// Makes the <see cref="DeliveryPipeline"/> that carries out a <see cref="DeliveryPlan"/> (the
/// Abstract Factory role, as <see cref="IGreetingDelivererFactory"/> is for deliverers). The plan
/// asks a factory for its pipeline instead of choosing how it is assembled, so a different
/// assembly can be supplied without changing the plan.
/// </summary>
internal interface IDeliveryPipelineFactory
{
    /// <summary>Creates the pipeline that carries out a plan.</summary>
    /// <param name="plan">The plan to carry out.</param>
    /// <returns>A pipeline that pulls from the plan's source and delivers through its deliverer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    DeliveryPipeline Create(DeliveryPlan plan);
}
