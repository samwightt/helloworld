using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Domain.Sources.Stacking;

using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Domain.Sources;

/// <summary>The standard layers of the greeting source stack, one named instance per concern.</summary>
internal static class GreetingSourceLayers
{
    /// <summary>The layer that turns a source that returns no greeting into a named failure.</summary>
    public static IGreetingSourceLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that refuses to produce a greeting from inside the production of one.</summary>
    public static IGreetingSourceLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant requests.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IGreetingSourceLayer
    {
        /// <inheritdoc />
        public IGreetingSource Wrap(IGreetingSource inner) => NonReentrantGreetingSource.Over(inner);
    }

    /// <summary>The layer that checks what the greeting source produces.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IGreetingSourceLayer
    {
        /// <inheritdoc />
        public IGreetingSource Wrap(IGreetingSource inner) => CheckedGreetingSource.Over(inner);
    }
}
