namespace Halcyon.Domain.Sources;

/// <summary>The standard layers of the greeting source stack, one named instance per concern.</summary>
internal static class GreetingSourceLayers
{
    /// <summary>The layer that turns a source that returns no greeting into a named failure.</summary>
    public static IGreetingSourceLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks what the greeting source produces.</summary>
    private sealed class CheckedLayer : IGreetingSourceLayer
    {
        /// <inheritdoc />
        public IGreetingSource Wrap(IGreetingSource inner) => CheckedGreetingSource.Over(inner);
    }
}
