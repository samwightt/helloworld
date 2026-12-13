namespace Halcyon.Application.Delivery.Pipeline;

/// <summary>
/// The production <see cref="IDeliveryPipelineFactory"/>: assembles a plan through
/// <see cref="DeliveryAssembler"/>, with its checked source and standard deliverer. A stateless
/// singleton.
/// </summary>
internal sealed class StandardDeliveryPipelineFactory : IDeliveryPipelineFactory
{
    /// <summary>The one instance; the factory holds no state.</summary>
    public static StandardDeliveryPipelineFactory Instance { get; } = new();

    /// <summary>Creates the factory; use <see cref="Instance"/>.</summary>
    private StandardDeliveryPipelineFactory()
    {
    }

    /// <inheritdoc />
    public DeliveryPipeline Create(DeliveryPlan plan) => DeliveryAssembler.PipelineFor(plan);
}
