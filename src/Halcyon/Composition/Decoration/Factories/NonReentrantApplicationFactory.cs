using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Composition.Factories;
using Halcyon.Application;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Decoration.Factories;

/// <summary>
/// A factory that refuses to be asked to create again while it is still creating: a factory graph
/// that loops back onto itself (a delegating factory wired to a decorator of itself) is reported by
/// name instead of recursing until the stack overflows. The flag is raised for the duration of one
/// creation and always lowered again, so a creation that fails does not poison the factory.
/// </summary>
internal sealed class NonReentrantApplicationFactory : IApplicationFactory
{
    /// <summary>The breach of a factory asked to create from inside its own creation.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("application factory", "to create an application", "creating one");

    /// <summary>The factory that does the creating.</summary>
    private readonly IApplicationFactory _inner;

    /// <summary>Refuses a creation started while another is in progress, and always releases afterwards.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates a factory guarding the given one.</summary>
    /// <param name="inner">The factory that does the creating.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantApplicationFactory(IApplicationFactory inner)
    {
        _inner = Require.NotNull(inner, typeof(NonReentrantApplicationFactory));
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Guards a factory against re-entrant creation.</summary>
    /// <param name="inner">The factory to guard.</param>
    /// <returns>A factory creating through <paramref name="inner"/>, one creation at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    public static NonReentrantApplicationFactory Over(IApplicationFactory inner) => new(inner);

    /// <summary>Creates an application through the inner factory, refusing a nested request.</summary>
    /// <returns>Whatever the inner factory creates.</returns>
    /// <exception cref="InvalidOperationException">A creation is already in progress.</exception>
    public IApplication Create()
    {
        return _guard.Compute(_inner, static factory => factory.Create());
    }
}
