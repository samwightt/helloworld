using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Output.Formatting;
namespace Halcyon.Output.Formatting.Stacking;

using Halcyon.Output.Formatting.Decorators;

/// <summary>
/// The standard layers of the formatter stack, one named instance per concern, so the stack is
/// assembled from vocabulary ("checked") rather than from a call to each decorator's factory.
/// </summary>
internal static class TextFormatterLayers
{
    /// <summary>The layer that refuses to format a value from inside the formatting of one.</summary>
    public static ITextFormatterLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant formatting.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), ITextFormatterLayer
    {
        /// <inheritdoc />
        public ITextFormatter<T> Wrap<T>(ITextFormatter<T> inner) => NonReentrantTextFormatter<T>.Over(inner);
    }

    /// <summary>The layer that fails a formatter which returns no text, at the formatter rather than at first use.</summary>
    public static ITextFormatterLayer Checked { get; } = new CheckedLayer();

    /// <summary>Refuses text longer than a greeting line can be; sits just outside <see cref="Checked"/>.</summary>
    public static ITextFormatterLayer Bounded { get; } = new BoundedLayer();

    /// <summary>The layer behind <see cref="Bounded"/>.</summary>
    private sealed class BoundedLayer() : Named("Bounded"), ITextFormatterLayer
    {
        /// <inheritdoc />
        public ITextFormatter<T> Wrap<T>(ITextFormatter<T> inner) => BoundedTextFormatter<T>.Over(inner);
    }

    /// <summary>The layer that refuses missing values before the formatter sees them.</summary>
    public static ITextFormatterLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that refuses missing values.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), ITextFormatterLayer
    {
        /// <inheritdoc />
        public ITextFormatter<T> Wrap<T>(ITextFormatter<T> inner) => GuardedTextFormatter<T>.Over(inner);
    }

    /// <summary>The layer that checks the text a formatter returns.</summary>
    private sealed class CheckedLayer() : Named("Checked"), ITextFormatterLayer
    {
        /// <inheritdoc />
        public ITextFormatter<T> Wrap<T>(ITextFormatter<T> inner) => CheckedTextFormatter<T>.Over(inner);
    }
}
