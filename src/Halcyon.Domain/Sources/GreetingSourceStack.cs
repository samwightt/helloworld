using Halcyon.Domain.Patterns.Sequencing;

namespace Halcyon.Domain.Sources;

/// <summary>
/// Assembles the production layers around a greeting source, in one place, like the other stacks:
/// the standard layers are folded innermost first. Delivery asks for "a source, made safe" instead of choosing decorators itself.
/// </summary>
internal static class GreetingSourceStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IGreetingSourceLayer> Layers =
        Chain<IGreetingSourceLayer>.Of([GreetingSourceLayers.Checked]);

    /// <summary>Wraps a greeting source in the standard layers.</summary>
    /// <param name="source">The greeting source to make safe.</param>
    /// <returns>A greeting source that delegates to <paramref name="source"/> and verifies what it produces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public static IGreetingSource Safe(IGreetingSource source) =>
        Layers.Wrapped(Argument.NotNull(source), static (inner, layer) => layer.Wrap(inner));
}
