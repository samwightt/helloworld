using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Pipeline.Running;
using Halcyon.Application.Delivery.Pipeline.Plans;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Pipeline.Factories;

/// <summary>
/// Base for decorators of an <see cref="IDeliveryPipelineFactory"/> that vet the pipeline it
/// assembles (a Template Method, as the deliverer and writer factory decorators are). It owns the
/// shared "reject a missing plan, create, then review the result", so a subclass only says what an
/// assembled pipeline must satisfy.
/// </summary>
internal abstract class DeliveryPipelineFactoryDecorator : Decorator<IDeliveryPipelineFactory>, IDeliveryPipelineFactory
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to decorate.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected DeliveryPipelineFactoryDecorator(IDeliveryPipelineFactory inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped factory or the review throws propagates.</exception>
    public DeliveryPipeline Create(DeliveryPlan plan)
    {
        if (plan is null)
        {
            throw new ArgumentNullException(nameof(plan), $"{TypeNames.Of(this)} was asked for a pipeline without a delivery plan.");
        }

        return Review(Inner.Create(plan));
    }

    /// <summary>Vets the pipeline the wrapped factory assembled.</summary>
    /// <param name="pipeline">What the factory returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The pipeline to hand out, normally <paramref name="pipeline"/>.</returns>
    protected abstract DeliveryPipeline Review(DeliveryPipeline? pipeline);
}
