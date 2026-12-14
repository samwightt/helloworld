using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Output.Writers.Factories;

/// <summary>The standard layers of the greeting writer factory stack, one named instance per concern.</summary>
internal static class GreetingWriterFactoryLayers
{
    /// <summary>The layer that refuses to create a writer from inside the creation of one.</summary>
    public static IGreetingWriterFactoryLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant creation.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IGreetingWriterFactoryLayer
    {
        /// <inheritdoc />
        public IGreetingWriterFactory Wrap(IGreetingWriterFactory inner) => NonReentrantGreetingWriterFactory.Over(inner);
    }

    /// <summary>The layer that turns a factory creating no writer into a named failure.</summary>
    public static IGreetingWriterFactoryLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks created writers are present.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IGreetingWriterFactoryLayer
    {
        /// <inheritdoc />
        public IGreetingWriterFactory Wrap(IGreetingWriterFactory inner) => CheckedGreetingWriterFactory.Over(inner);
    }
}
