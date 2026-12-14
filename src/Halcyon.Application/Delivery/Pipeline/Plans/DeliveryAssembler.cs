using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Deliverers.Factories;
using Halcyon.Domain.Sources;
using Halcyon.Application.Delivery.Deliverers;

namespace Halcyon.Application.Delivery.Pipeline.Plans;

/// <summary>
/// Puts a <see cref="DeliveryPlan"/> together into the objects that carry it out (the Builder
/// role, apart from the data it builds from): the source the plan names, made safe to consume, the
/// deliverer its writer and observer make up, and the pipeline joining the two. The plan used to
/// build these itself, so it was both a description and a factory; here it is only the
/// description and this class owns how the parts become a running delivery, so changing the
/// assembly never touches the data and the data can be shared and compared without carrying
/// behaviour.
/// </summary>
internal static class DeliveryAssembler
{
    /// <summary>Makes a plan's source safe to consume.</summary>
    /// <param name="plan">The plan whose source is used.</param>
    /// <returns>A source that supplies the plan's greetings, or fails if the plan's source supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public static IGreetingSource SourceFor(DeliveryPlan plan)
    {
        if (plan is null)
        {
            throw new ArgumentNullException(nameof(plan), "There is no delivery plan to assemble a greeting source from.");
        }

        return GreetingSourceStack.Safe(plan.Source);
    }

    /// <summary>Makes the deliverer for a plan: its writer, with its observer told about each delivery.</summary>
    /// <param name="plan">The plan whose writer and observer are used.</param>
    /// <returns>A deliverer that writes to the plan's writer and notifies the plan's observer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plan"/> is <see langword="null"/>.</exception>
    public static IGreetingDeliverer DelivererFor(DeliveryPlan plan) =>
        DelivererFor(plan, StandardGreetingDelivererFactory.Instance);

    /// <summary>
    /// Makes the deliverer for a plan through a chosen factory, so which deliverer a plan gets is
    /// the factory's decision and the assembler only supplies what the plan holds (its writer and
    /// its observer). The standard deliverer is this with the standard factory.
    /// </summary>
    /// <param name="plan">The plan whose writer and observer are used.</param>
    /// <param name="deliverers">Makes the deliverer from the plan's writer and observer.</param>
    /// <returns>The deliverer <paramref name="deliverers"/> creates for the plan.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The factory created no deliverer.</exception>
    public static IGreetingDeliverer DelivererFor(DeliveryPlan plan, IGreetingDelivererFactory deliverers)
    {
        if (plan is null)
        {
            throw new ArgumentNullException(nameof(plan), "There is no delivery plan to assemble a deliverer from.");
        }

        if (deliverers is null)
        {
            throw new ArgumentNullException(nameof(deliverers), "There is no deliverer factory to assemble the plan's deliverer with.");
        }

        return plan.Target.DelivererFrom(GreetingDelivererFactoryStack.Safe(deliverers));
    }

    /// <summary>Assembles a plan into a runnable pipeline.</summary>
    /// <param name="plan">The plan to assemble.</param>
    /// <param name="deliverers">Makes the pipeline's deliverer from the plan's writer and observer.</param>
    /// <returns>A pipeline that pulls from the plan's safe source and delivers through the deliverer <paramref name="deliverers"/> creates.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The factory created no deliverer.</exception>
    public static DeliveryPipeline PipelineFor(DeliveryPlan plan, IGreetingDelivererFactory deliverers) =>
        DeliveryPipeline.Of(SourceFor(plan), DelivererFor(plan, deliverers));
}
