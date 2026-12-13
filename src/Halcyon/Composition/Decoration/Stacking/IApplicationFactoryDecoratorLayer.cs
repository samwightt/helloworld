using Halcyon.Composition.Decoration.Decorators;

namespace Halcyon.Composition.Decoration.Stacking;

/// <summary>
/// One layer of the standard factory decorator stack (a Strategy for how to wrap a decorator):
/// adds a single concern around the decorator beneath it. A layer knows what it adds but not where
/// in the stack it sits, so the order lives in <see cref="FactoryDecoratorStack"/> alone.
/// </summary>
internal interface IApplicationFactoryDecoratorLayer
{
    /// <summary>Wraps a decorator with this layer's concern.</summary>
    /// <param name="inner">The decorator beneath this layer.</param>
    /// <returns>A decorator that decorates with <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IApplicationFactoryDecorator Wrap(IApplicationFactoryDecorator inner);
}
