using Halcyon.Application.Delivery.Receipts;
using Halcyon.Application.Delivery;
using Halcyon.Domain;
using Halcyon.Output.Writers;

namespace Halcyon.Application.Delivery.Receipts;

/// <summary>
/// A greeting that has been written (a value object whose only way in is the write itself). The
/// write-then-receipt rule used to live inside <see cref="DeliveryReceipt"/>, so the receipt both
/// recorded a delivery and performed it. Splitting the two gives the act of writing its own type:
/// holding a <see cref="WrittenGreeting"/> is proof the writer returned normally, and the receipt
/// is simply what that proof turns into.
/// </summary>
internal sealed class WrittenGreeting
{
    /// <summary>The greeting that was written.</summary>
    private readonly Greeting _greeting;

    /// <summary>Records a greeting that has just been written.</summary>
    /// <param name="greeting">The greeting that was written.</param>
    private WrittenGreeting(Greeting greeting) => _greeting = greeting;

    /// <summary>Writes a greeting, then records that it was written.</summary>
    /// <param name="writer">Writes the greeting.</param>
    /// <param name="greeting">The greeting to write.</param>
    /// <returns>The record of the completed write.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the writer throws propagates; nothing is recorded.</exception>
    public static WrittenGreeting By(IGreetingWriter writer, Greeting greeting)
    {
        Argument.NotNull(writer, typeof(WrittenGreeting));
        Argument.NotNull(greeting, typeof(WrittenGreeting));
        writer.Write(greeting);
        return new WrittenGreeting(greeting);
    }

    /// <summary>The greeting that was written.</summary>
    public Greeting Greeting => _greeting;

    /// <summary>Issues the receipt for the completed write.</summary>
    /// <returns>A receipt for the written greeting.</returns>
    public DeliveryReceipt ToReceipt() => DeliveryReceipt.For(_greeting);
}
