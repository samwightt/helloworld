using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Application.Delivery.Deliverers;

namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// The production <see cref="IDeliveryPipelineFactory"/>: assembles a plan through
/// <see cref="DeliveryAssembler"/>, with its checked source and the deliverers a given
/// <see cref="IGreetingDelivererFactory"/> creates. <see cref="Instance"/> uses the standard
/// deliverer stack; <see cref="Using"/> lets the choice of deliverer be made where the factory is
/// made, not fixed inside the assembler.
/// </summary>
internal sealed class StandardDeliveryPipelineFactory : IDeliveryPipelineFactory
{
    /// <summary>The factory over the standard deliverer stack.</summary>
    public static StandardDeliveryPipelineFactory Instance { get; } = Using(StandardGreetingDelivererFactory.Instance);

    /// <summary>Creates the deliverer for each assembled pipeline.</summary>
    private readonly IGreetingDelivererFactory _deliverers;

    /// <summary>Creates the factory over a deliverer factory.</summary>
    /// <param name="deliverers">Creates the deliverer of each pipeline.</param>
    /// <exception cref="ArgumentNullException"><paramref name="deliverers"/> is <see langword="null"/>.</exception>
    private StandardDeliveryPipelineFactory(IGreetingDelivererFactory deliverers)
    {
        _deliverers = Argument.NotNull(deliverers, typeof(StandardDeliveryPipelineFactory));
    }

    /// <summary>Makes a pipeline factory whose pipelines deliver through the given deliverer factory.</summary>
    /// <param name="deliverers">Creates the deliverer of each pipeline.</param>
    /// <returns>A factory assembling plans with <paramref name="deliverers"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="deliverers"/> is <see langword="null"/>.</exception>
    public static StandardDeliveryPipelineFactory Using(IGreetingDelivererFactory deliverers) => new(deliverers);

    /// <inheritdoc />
    public DeliveryPipeline Create(DeliveryPlan plan) => DeliveryAssembler.PipelineFor(plan, _deliverers);
}
