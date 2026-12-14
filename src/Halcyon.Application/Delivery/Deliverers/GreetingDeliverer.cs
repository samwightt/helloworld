using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Output;
using Halcyon.Output.Writers;

namespace Halcyon.Application.Delivery.Deliverers;

/// <summary>
/// Delivers one greeting that is already in hand: writes it and issues a receipt. The plain
/// delivery half of the delivery command, as an object of its own, so it needs no source and no
/// observer; anything that holds a greeting and a writer can use it, and decorators add the rest.
/// </summary>
internal sealed class GreetingDeliverer : IGreetingDeliverer
{
    /// <summary>Writes each greeting delivered.</summary>
    private readonly IGreetingWriter _writer;

    /// <summary>Creates a deliverer over a writer.</summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public GreetingDeliverer(IGreetingWriter writer)
    {
        _writer = Argument.NotNull(writer, typeof(GreetingDeliverer));
    }

    /// <summary>
    /// Makes the plain deliverer for a writer. The stack that layers receipt checks and observation
    /// over it asks for the innermost layer by what it does (it writes), not by calling a
    /// constructor, so how a plain deliverer is made can change in one place.
    /// </summary>
    /// <param name="writer">Writes each greeting delivered.</param>
    /// <returns>A deliverer that writes through <paramref name="writer"/> and issues a receipt.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public static GreetingDeliverer Writing(IGreetingWriter writer) => new(writer);

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the writer throws propagates; no receipt is issued.</exception>
    public DeliveryReceipt Deliver(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), $"{TypeNames.Of(this)} was asked to deliver a missing greeting.");
        }

        return DeliveryReceipt.AfterWriting(_writer, greeting);
    }
}
