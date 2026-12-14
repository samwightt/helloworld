using Halcyon.Composition.Factories;
using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Support;

using Halcyon.Domain.Patterns.Layering;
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
        Chain<IApplicationFactoryLayer>.Of([ApplicationFactoryLayers.Checked, ApplicationFactoryLayers.NonReentrant, ApplicationFactoryLayers.Synchronized])
            .ValidatorInnermost(ApplicationFactoryLayers.Checked)
            .DistinctLayerTypes()
            .LockOutsideGuard(ApplicationFactoryLayers.Synchronized, ApplicationFactoryLayers.NonReentrant);

    /// <summary>Wraps a factory in the standard layers.</summary>
    /// <param name="factory">The factory to make safe.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s applications and verifies each one exists, one creation at a time; <paramref name="factory"/> itself when it is already safe.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static SafeApplicationFactory Safe(IApplicationFactory factory)
    {
        if (Require.NotNull(factory) is SafeApplicationFactory safe)
        {
            return safe;
        }

        return Layered(factory);
    }

    /// <summary>Applies every standard layer, then marks the result so it is never layered twice.</summary>
    /// <param name="factory">The factory to layer.</param>
    /// <returns>The layered factory, marked safe.</returns>
    private static SafeApplicationFactory Layered(IApplicationFactory factory) =>
        SafeApplicationFactory.Marking(Layers.Wrapped(factory, static (inner, layer) => layer.Wrap(inner)));
}
