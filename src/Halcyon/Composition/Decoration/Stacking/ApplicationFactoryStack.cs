using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Support;

namespace Halcyon.Composition.Decoration.Stacking;

/// <summary>
/// Assembles the layers every application factory gets before it is used, in one place, as
/// <c>CommandStack</c> does for commands: today the check that the factory really creates an
/// application. The host asks the stack for "a factory, made safe" instead of choosing decorators
/// itself, so a layer added later is added once and every host gets it.
/// </summary>
internal static class ApplicationFactoryStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IApplicationFactoryLayer> Layers =
        Chain<IApplicationFactoryLayer>.Of([ApplicationFactoryLayers.Checked, ApplicationFactoryLayers.NonReentrant]);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s applications and verifies each one exists, one creation at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static IApplicationFactory Safe(IApplicationFactory factory) =>
        Layers.Fold(Require.NotNull(factory), static (inner, layer) => layer.Wrap(inner));
}
