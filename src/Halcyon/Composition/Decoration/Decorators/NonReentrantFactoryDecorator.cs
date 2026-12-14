using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Composition.Factories;
using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Composition.Decoration.Decorators;

/// <summary>
/// Decorates an <see cref="IApplicationFactoryDecorator"/> so it refuses to decorate a factory from
/// inside its own decorating. A decorator that decorates the factory it was given by asking itself
/// to decorate another would otherwise recurse until the stack overflowed; with this layer the
/// loop is reported by name, and the shared <see cref="ReentryGuard"/> is released even when
/// decorating fails.
/// </summary>
internal sealed class NonReentrantFactoryDecorator : IApplicationFactoryDecorator
{
    /// <summary>The breach of a factory decorated from inside the decorating of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("factory decorator", "to decorate", "decorating");

    /// <summary>The decorator that does the work.</summary>
    private readonly IApplicationFactoryDecorator _stage;

    /// <summary>Refuses a decorating started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="stage">The decorator to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stage"/> is <see langword="null"/>.</exception>
    private NonReentrantFactoryDecorator(IApplicationFactoryDecorator stage)
    {
        _stage = Require.NotNull(stage, typeof(NonReentrantFactoryDecorator));
        _guard = ReentryGuard.Beneath(Reentered, stage);
    }

    /// <summary>Wraps a decorator so it cannot be re-entered.</summary>
    /// <param name="stage">The decorator to guard.</param>
    /// <returns>A decorator that decorates one factory at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stage"/> is <see langword="null"/>.</exception>
    public static NonReentrantFactoryDecorator Over(IApplicationFactoryDecorator stage) => new(stage);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A factory is already being decorated.</exception>
    public IApplicationFactory Decorate(IApplicationFactory inner) => _guard.Compute((_stage, inner), DecorateThrough);

    /// <summary>Decorates a factory with the wrapped decorator while the guard is held.</summary>
    /// <param name="call">The wrapped decorator and the factory to decorate.</param>
    /// <returns>What the wrapped decorator returned.</returns>
    private static IApplicationFactory DecorateThrough((IApplicationFactoryDecorator Stage, IApplicationFactory Inner) call)
    {
        var decorated = call.Stage.Decorate(call.Inner);
        return decorated;
    }
}
