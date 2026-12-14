using Halcyon.Composition.Support;
using Halcyon.Application;

namespace Halcyon.Composition.Factories;

/// <summary>
/// Base for factories that are, in effect, a named front for another factory (a Proxy): it holds
/// the factory that does the work and forwards every <see cref="Create"/> to it. Concrete
/// subclasses contribute only a name, a way to obtain the target and any static conveniences, and
/// cannot forget to validate or forward.
/// </summary>
internal abstract class DelegatingApplicationFactory : IApplicationFactory
{
    /// <summary>The factory every call is forwarded to.</summary>
    private readonly IApplicationFactory _target;

    /// <summary>Stores the factory to forward to.</summary>
    /// <param name="target">The factory that does the work.</param>
    /// <exception cref="ArgumentNullException"><paramref name="target"/> is <see langword="null"/>.</exception>
    protected DelegatingApplicationFactory(IApplicationFactory target)
    {
        _target = Require.NotNull(target, typeof(DelegatingApplicationFactory));
    }

    /// <inheritdoc />
    public IApplication Create() => _target.Create();
}
