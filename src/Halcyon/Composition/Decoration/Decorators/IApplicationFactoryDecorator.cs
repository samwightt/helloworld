using Halcyon.Composition.Factories;

namespace Halcyon.Composition.Decoration.Decorators;

/// <summary>
/// One stage of the application's decorator stack: wraps a factory in another factory that adds a
/// cross-cutting concern (failure handling, ...). A stage knows what it adds but not where in the
/// stack it sits, so the builder alone decides the order.
/// </summary>
internal interface IApplicationFactoryDecorator
{
    /// <summary>Wraps a factory.</summary>
    /// <param name="inner">The factory to wrap.</param>
    /// <returns>A factory whose applications carry this stage's concern.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IApplicationFactory Decorate(IApplicationFactory inner);
}
