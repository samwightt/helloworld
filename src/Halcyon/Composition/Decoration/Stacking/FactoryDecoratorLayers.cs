using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Composition.Decoration.Decorators;

namespace Halcyon.Composition.Decoration.Stacking;

/// <summary>The standard layers of the factory decorator stack, one named instance per concern.</summary>
internal static class FactoryDecoratorLayers
{
    /// <summary>The layer that refuses to decorate a factory from inside the decorating of one.</summary>
    public static IApplicationFactoryDecoratorLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant decorating.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IApplicationFactoryDecoratorLayer
    {
        /// <inheritdoc />
        public IApplicationFactoryDecorator Wrap(IApplicationFactoryDecorator inner) => NonReentrantFactoryDecorator.Over(inner);
    }

    /// <summary>The layer that turns a decorator returning no factory into a named failure.</summary>
    public static IApplicationFactoryDecoratorLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that checks the factories decorators return.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IApplicationFactoryDecoratorLayer
    {
        /// <inheritdoc />
        public IApplicationFactoryDecorator Wrap(IApplicationFactoryDecorator inner) => CheckedFactoryDecorator.Over(inner);
    }
}
