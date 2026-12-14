using Halcyon.Composition.Factories;
using Halcyon.Application.Stacking;
using Halcyon.Composition.Support;
using Halcyon.Application;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// Base for factories that wrap every application another factory creates (the factory-side
/// counterpart of <c>ApplicationDecorator</c>). Holds and validates the wrapped factory and
/// fixes the order of events in <see cref="Create"/>: create the inner application first, then
/// let the subclass wrap it, so subclasses only say how to wrap one application.
/// </summary>
internal abstract class WrappingApplicationFactory : IApplicationFactory
{
    /// <summary>The factory whose applications get wrapped.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Stores the factory to wrap.</summary>
    /// <param name="inner">The factory whose applications get wrapped.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected WrappingApplicationFactory(IApplicationFactory inner)
    {
        _inner = Require.NotNull(inner);
    }

    /// <inheritdoc />
    public IApplication Create() => Wrap(_inner.Create());

    /// <summary>Wraps one freshly created application.</summary>
    /// <param name="application">The application the inner factory created.</param>
    /// <returns>The application to hand to the caller.</returns>
    protected abstract IApplication Wrap(IApplication application);
}
