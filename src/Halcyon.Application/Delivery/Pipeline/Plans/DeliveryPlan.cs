using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Factories;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Output;
using Halcyon.Domain.Sources;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

namespace Halcyon.Application.Delivery.Pipeline.Plans;

/// <summary>
/// Everything a greeting delivery needs, as one value (the Parameter Object pattern): where the
/// greeting comes from, where it is written, and who is told afterwards. The three used to travel
/// as loose arguments through every constructor and factory between the entry point and the
/// command, each re-validating them; bundled, they are validated once and can be passed, and
/// later extended, as a unit.
/// </summary>
internal sealed record DeliveryPlan
{
    /// <summary>Creates a plan from its three parts.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Writes the greeting.</param>
    /// <param name="observer">Told about the delivery once it is written.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliveryPlan(IGreetingSource source, IGreetingWriter writer, IDeliveryObserver observer)
    {
        Source = source ?? throw Missing(nameof(source), "a source to draw the greeting from");
        Writer = writer ?? throw Missing(nameof(writer), "a writer to write the greeting with");
        Observer = observer ?? throw Missing(nameof(observer), "an observer to tell about the delivery");
    }

    /// <summary>Builds the exception for a part of the plan that was not supplied.</summary>
    /// <param name="parameter">The constructor parameter that was <see langword="null"/>.</param>
    /// <param name="needed">What the plan needs it for.</param>
    /// <returns>An <see cref="ArgumentNullException"/> saying what the delivery plan is missing.</returns>
    private static ArgumentNullException Missing(string parameter, string needed) =>
        new(parameter, $"A delivery plan needs {needed}.");

    /// <summary>Creates a plan from its source and its target.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="target">Where the greeting is written and who is told.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DeliveryPlan(IGreetingSource source, DeliveryTarget target)
        : this(source, Targeted(target).Writer, target.Observer)
    {
    }

    /// <summary>Insists a delivery target was given.</summary>
    /// <param name="target">The writer and observer pair.</param>
    /// <returns><paramref name="target"/>, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="target"/> is <see langword="null"/>; the message says the plan needs a target to deliver to.</exception>
    private static DeliveryTarget Targeted(DeliveryTarget? target) =>
        target ?? throw Missing(nameof(target), "a target (a writer and an observer) to deliver to");

    /// <summary>Supplies the greeting to deliver.</summary>
    public IGreetingSource Source { get; }

    /// <summary>Writes the greeting.</summary>
    public IGreetingWriter Writer { get; }

    /// <summary>Told about the delivery once it is written.</summary>
    public IDeliveryObserver Observer { get; }

    /// <summary>The writer and observer of this plan as one target, so the parts that always travel together are asked for together.</summary>
    public DeliveryTarget Target => DeliveryTarget.Of(Writer, Observer);

    /// <summary>Plans a delivery that nobody observes.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Writes the greeting.</param>
    /// <returns>A plan with an observer-less (empty composite) observer.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static DeliveryPlan Of(IGreetingSource source, IGreetingWriter writer) =>
        new(source, writer, CompositeDeliveryObserver.Of());

    /// <summary>
    /// Plans a delivery whose observer is the program's explicit "nobody is listening" choice, the
    /// silent composite, so the default for an unobserved delivery is named and decided on the plan
    /// instead of by each application that needs it, and can later be extended with
    /// <c>Then</c> like any other composite.
    /// </summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <param name="writer">Writes the greeting.</param>
    /// <returns>A plan observed only by <see cref="NullDeliveryObserver.Instance"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static DeliveryPlan Silently(IGreetingSource source, IGreetingWriter writer) =>
        Of(source, writer).Observing(CompositeDeliveryObserver.Silent());

    /// <summary>Copies the plan with a different observer, keeping its source and writer.</summary>
    /// <param name="observer">Told about the delivery once it is written.</param>
    /// <returns>A new plan; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public DeliveryPlan Observing(IDeliveryObserver observer) => new(Source, Target.Observing(observer));

    /// <summary>
    /// Assembles the plan into a runnable pipeline. The plan stays a description; the
    /// <see cref="DeliveryAssembler"/> knows how its parts are put together and the pipeline is what
    /// runs.
    /// </summary>
    /// <returns>A pipeline that pulls from the plan's checked source and delivers through the plan's deliverer.</returns>
    public DeliveryPipeline ToPipeline() => ToPipeline(StandardDeliveryPipelineFactory.Instance);

    /// <summary>Assembles the plan into a pipeline through a chosen factory.</summary>
    /// <param name="pipelines">Makes the pipeline for this plan.</param>
    /// <returns>The pipeline <paramref name="pipelines"/> creates for the plan.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pipelines"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The factory assembled no pipeline.</exception>
    public DeliveryPipeline ToPipeline(IDeliveryPipelineFactory pipelines) =>
        DeliveryPipelineFactoryStack.Safe(pipelines).Create(this);

    /// <summary>Turns the plan into the command that carries it out.</summary>
    /// <returns>A command that delivers the plan's greeting, writes it and notifies its observer.</returns>
    public DeliverGreetingCommand ToCommand() => new(this);
}
