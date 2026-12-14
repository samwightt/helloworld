using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// Decorates an <see cref="IDeliveryPipelineFactory"/> so a factory that breaks its contract by
/// assembling no pipeline fails at the factory, with a message naming the problem, instead of
/// handing the command a missing pipeline that only fails when the greeting is first delivered. The
/// last of the application's factories to get the check the source, deliverer and writer factories
/// already have, now that <see cref="DeliveryPlan.ToPipeline(IDeliveryPipelineFactory)"/> accepts any factory.
/// </summary>
internal sealed class CheckedDeliveryPipelineFactory : DeliveryPipelineFactoryDecorator
{
    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The factory to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the requests and the empty answers, to say which request came back empty.</summary>
    private readonly RequestLedger _ledger = new();

    private CheckedDeliveryPipelineFactory(IDeliveryPipelineFactory inner) : base(inner)
    {
    }

    /// <summary>Wraps a factory so the pipelines it assembles are checked.</summary>
    /// <param name="factory">The factory to check.</param>
    /// <returns>A factory that assembles <paramref name="factory"/>'s pipelines, or fails if it assembles none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    public static CheckedDeliveryPipelineFactory Over(IDeliveryPipelineFactory factory) => new(factory);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped factory assembled no pipeline.</exception>
    protected override DeliveryPipeline Review(DeliveryPipeline? pipeline)
    {
        var request = _ledger.Begin();
        return pipeline ?? throw NoPipeline(request).ToException();
    }

    /// <summary>Words the failure of a factory that assembles no pipeline, naming the chain and where to look.</summary>
    /// <returns>The breach naming the wrapped object's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoPipeline(long request) =>
        Breach.Of($"The pipeline factory {Decorations.Describe(Inner)} assembled no pipeline. {Decorations.Blame(Inner, "assembled nothing", "dropped the pipeline")}{_ledger.Failed(request)}");
}
