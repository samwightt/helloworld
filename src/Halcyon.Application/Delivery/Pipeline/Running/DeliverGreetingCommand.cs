using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Commands;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Pipeline.Running;

/// <summary>
/// The single unit of work the application performs: take the next greeting from a source and
/// hand it to a writer (the Command pattern). Keeping it apart from <see cref="GreetingApp"/>
/// separates "what is done" from "how the process reports the outcome of doing it".
/// </summary>
internal sealed class DeliverGreetingCommand : ICommand<DeliveryReceipt>
{
    /// <summary>The plan's runnable form, assembled on the first execution and reused by every later one.</summary>
    private readonly Assembled<DeliveryPipeline> _pipeline;

    /// <summary>Creates the command from its collaborators.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(IGreetingSource source, IGreetingWriter writer)
        : this(source, writer, CompositeDeliveryObserver.Of())
    {
    }

    /// <summary>Creates the command from its collaborators and an observer of its deliveries.</summary>
    /// <param name="source">Supplies the greeting.</param>
    /// <param name="writer">Delivers the greeting.</param>
    /// <param name="observer">Told about each delivery after it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer)
        : this(new DeliveryPlan(source, writer, observer))
    {
    }

    /// <summary>Creates the command that carries out a delivery plan.</summary>
    /// <param name="plan">Where the greeting comes from, where it goes, and who is told.</param>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public DeliverGreetingCommand(DeliveryPlan plan)
    {
        if (plan is null)
        {
            throw new ArgumentNullException(nameof(plan), "A command to deliver a greeting needs a delivery plan to carry out.");
        }

        _pipeline = Assembled<DeliveryPipeline>.By(plan.ToPipeline);
    }

    /// <inheritdoc />
    public DeliveryReceipt Execute() => _pipeline.Value.Run();
}
