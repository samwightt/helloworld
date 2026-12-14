using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// Decorates an <see cref="IDeliveryPipelineFactory"/> so it refuses to create a pipeline while it
/// is still creating one. A factory that assembles a pipeline by asking itself for another would
/// otherwise recurse until the stack overflowed; with this layer the loop is reported by name, and
/// the shared <see cref="ReentryGuard"/> is released even when creating fails.
/// </summary>
internal sealed class NonReentrantDeliveryPipelineFactory : Decorator<IDeliveryPipelineFactory>, IDeliveryPipelineFactory
{
    /// <summary>The breach of a pipeline requested from inside the creation of one.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("delivery pipeline factory", "to create a pipeline", "creating one");

    /// <summary>Refuses a creation started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantDeliveryPipelineFactory(IDeliveryPipelineFactory inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a factory so it cannot be re-entered.</summary>
    /// <param name="factory">The factory to guard.</param>
    /// <returns>A factory that creates one pipeline at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static NonReentrantDeliveryPipelineFactory Over(IDeliveryPipelineFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A pipeline is already being created.</exception>
    public DeliveryPipeline Create(DeliveryPlan plan) =>
        _guard.Compute((Inner, plan), static state => state.Inner.Create(state.plan));
}
