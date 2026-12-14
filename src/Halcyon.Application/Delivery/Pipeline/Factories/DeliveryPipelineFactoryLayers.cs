using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>The standard layers of the delivery pipeline factory stack, one named instance per concern.</summary>
internal static class DeliveryPipelineFactoryLayers
{
    /// <summary>The layer that refuses to create a pipeline from inside the creation of one.</summary>
    public static IDeliveryPipelineFactoryLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant creation.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IDeliveryPipelineFactoryLayer
    {
        /// <inheritdoc />
        public IDeliveryPipelineFactory Wrap(IDeliveryPipelineFactory inner) => NonReentrantDeliveryPipelineFactory.Over(inner);
    }

    /// <summary>The layer that turns a factory assembling no pipeline into a named failure.</summary>
    public static IDeliveryPipelineFactoryLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks what the factory creates.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IDeliveryPipelineFactoryLayer
    {
        /// <inheritdoc />
        public IDeliveryPipelineFactory Wrap(IDeliveryPipelineFactory inner) => CheckedDeliveryPipelineFactory.Over(inner);
    }
}
