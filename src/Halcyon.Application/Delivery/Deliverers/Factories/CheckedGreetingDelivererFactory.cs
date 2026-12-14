using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// Decorates an <see cref="IGreetingDelivererFactory"/> so a factory that breaks its contract by
/// creating no deliverer fails at the factory, with a message naming the problem, instead of
/// handing the pipeline a missing deliverer that only fails when a greeting is first delivered.
/// The application-side counterpart of the output layer's checked factories, now that
/// <see cref="DeliveryAssembler.DelivererFor(DeliveryPlan, IGreetingDelivererFactory)"/> lets any
/// factory be supplied.
/// </summary>
internal sealed class CheckedGreetingDelivererFactory : GreetingDelivererFactoryDecorator
{
    /// <summary>The breach of a factory that creates nothing.</summary>
    private static readonly Breach NoDeliverer = Breach.Of("The deliverer factory created no deliverer.");

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedGreetingDelivererFactory(IGreetingDelivererFactory inner) : base(inner)
    {
    }

    /// <summary>Wraps a factory so the deliverers it creates are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that creates <paramref name="factory"/>'s deliverers, or fails if it creates none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedGreetingDelivererFactory Over(IGreetingDelivererFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory created no deliverer.</exception>
    protected override IGreetingDeliverer Review(IGreetingDeliverer? deliverer) => NoDeliverer.About(Inner).Unless(deliverer);
}
