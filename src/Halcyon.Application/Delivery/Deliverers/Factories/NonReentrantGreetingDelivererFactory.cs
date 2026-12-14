using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.Delivery.Observation;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Output.Writers;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// Decorates an <see cref="IGreetingDelivererFactory"/> so it refuses to create a deliverer while it
/// is still creating one. A factory that builds a deliverer by asking itself for another would
/// otherwise recurse until the stack overflowed; with this layer the loop is reported by name, and
/// the shared <see cref="ReentryGuard"/> is released even when creating fails.
/// </summary>
internal sealed class NonReentrantGreetingDelivererFactory : Decorator<IGreetingDelivererFactory>, IGreetingDelivererFactory
{
    /// <summary>The breach of a deliverer requested from inside the creation of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("greeting deliverer factory", "to create a deliverer", "creating one");

    /// <summary>Refuses a creation started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantGreetingDelivererFactory(IGreetingDelivererFactory inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a factory so it cannot be re-entered.</summary>
    /// <param name="factory">The factory to guard.</param>
    /// <returns>A factory that creates one deliverer at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static NonReentrantGreetingDelivererFactory Over(IGreetingDelivererFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A deliverer is already being created.</exception>
    public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer) =>
        _guard.Compute((Inner, writer, observer), static state => state.Inner.Create(state.writer, state.observer));
}
