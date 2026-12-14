using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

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
    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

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
    protected override IGreetingDeliverer Review(IGreetingDeliverer? deliverer)
    {
        var request = _ledger.Begin();
        return deliverer ?? throw NoDeliverer(request).ToException();
    }

    /// <summary>Words the failure of a factory that creates no deliverer, naming the chain and where to look.</summary>
    /// <returns>The breach naming the wrapped object's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoDeliverer(long request) =>
        Breach.Of($"The deliverer factory {Decorations.Describe(Inner)} created no deliverer. {Decorations.Blame(Inner, "created nothing", "dropped the deliverer")}{_ledger.Failed(request)}");
}
