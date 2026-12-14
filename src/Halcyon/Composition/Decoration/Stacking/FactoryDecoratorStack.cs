using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Composition.Decoration.Stacking;

/// <summary>
/// Assembles the production layers around a factory decorator, in one place, like the other stacks:
/// the standard layers are folded innermost first. Failure handling asks for "a decorator, made
/// safe" instead of choosing wrappers itself.
/// </summary>
internal static class FactoryDecoratorStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IApplicationFactoryDecoratorLayer> Layers =
        Chain<IApplicationFactoryDecoratorLayer>.Of([FactoryDecoratorLayers.Checked, FactoryDecoratorLayers.NonReentrant])
            .ValidatorInnermost(FactoryDecoratorLayers.Checked)
            .DistinctLayerTypes()
            .ReentryGuardOutermost(FactoryDecoratorLayers.NonReentrant);

    /// <summary>Wraps a decorator in the standard layers.</summary>
    /// <param name="decorator">The decorator to make safe.</param>
    /// <returns>A decorator that decorates with <paramref name="decorator"/> and verifies the factory it returns.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="decorator"/> is <see langword="null"/>.</exception>
    public static IApplicationFactoryDecorator Safe(IApplicationFactoryDecorator decorator) =>
        Layers.WrappedOnce<IApplicationFactoryDecorator, NonReentrantFactoryDecorator>(Require.NotNull(decorator), static (inner, layer) => layer.Wrap(inner));
}
