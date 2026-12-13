namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>The standard layers of the greeting deliverer factory stack, one named instance per concern.</summary>
internal static class GreetingDelivererFactoryLayers
{
    /// <summary>The layer that turns a factory creating no deliverer into a named failure.</summary>
    public static IGreetingDelivererFactoryLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks what the factory creates.</summary>
    private sealed class CheckedLayer : IGreetingDelivererFactoryLayer
    {
        /// <inheritdoc />
        public IGreetingDelivererFactory Wrap(IGreetingDelivererFactory inner) => CheckedGreetingDelivererFactory.Over(inner);
    }
}
