using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// A factory whose creations take turns when asked from different threads, so the layers an
/// application is assembled from are never built by two callers at once. Placed outside
/// <see cref="NonReentrantApplicationFactory"/>, a second thread waits its turn while a creation
/// started from inside the creation itself is still refused by name.
/// </summary>
internal sealed class SynchronizedApplicationFactory : IApplicationFactory
{
    /// <summary>The factory that does the creating.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Makes callers take turns.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(SynchronizedApplicationFactory));

    /// <summary>Creates a factory serialising the given one.</summary>
    /// <param name="inner">The factory that does the creating.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedApplicationFactory(IApplicationFactory inner)
    {
        _inner = Require.NotNull(inner, typeof(SynchronizedApplicationFactory));
    }

    /// <summary>Makes a factory's creations take turns.</summary>
    /// <param name="inner">The factory to serialise.</param>
    /// <returns>A factory creating through <paramref name="inner"/> one creation at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static SynchronizedApplicationFactory Over(IApplicationFactory inner) => new(inner);

    /// <summary>Creates an application through the inner factory, taking turns with other callers.</summary>
    /// <returns>Whatever the inner factory creates.</returns>
    public IApplication Create() => _gate.Compute(_inner, static factory => factory.Create());
}
