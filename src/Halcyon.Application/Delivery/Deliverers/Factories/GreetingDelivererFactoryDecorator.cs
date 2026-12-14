using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Deliverers;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Writers;
using Halcyon.Application.Delivery.Observation;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Deliverers.Factories;

/// <summary>
/// Base for decorators of an <see cref="IGreetingDelivererFactory"/> that vet the deliverer it
/// creates (a Template Method, like the output layer's factory decorators). It owns the shared
/// "reject missing arguments, create, then review the result" so a subclass only says what a
/// created deliverer must satisfy.
/// </summary>
internal abstract class GreetingDelivererFactoryDecorator : Decorator<IGreetingDelivererFactory>, IGreetingDelivererFactory
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to decorate.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingDelivererFactoryDecorator(IGreetingDelivererFactory inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped factory or the review throws propagates.</exception>
    public IGreetingDeliverer Create(IGreetingWriter writer, IDeliveryObserver observer)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer), $"{TypeNames.Of(this)} cannot create a deliverer without a writer to deliver with.");
        }

        if (observer is null)
        {
            throw new ArgumentNullException(nameof(observer), $"{TypeNames.Of(this)} cannot create a deliverer without an observer to tell.");
        }

        return Review(Inner.Create(writer, observer));
    }

    /// <summary>Vets the deliverer the wrapped factory created.</summary>
    /// <param name="deliverer">What the factory returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The deliverer to hand out, normally <paramref name="deliverer"/>.</returns>
    protected abstract IGreetingDeliverer Review(IGreetingDeliverer? deliverer);
}
