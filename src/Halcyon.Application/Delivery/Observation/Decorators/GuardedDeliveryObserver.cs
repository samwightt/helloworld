using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Observation.Decorators;

/// <summary>
/// Decorates an <see cref="IDeliveryObserver"/> so a missing receipt is refused before any
/// observer is told about it, with the same <see cref="ArgumentNullException"/> whichever observer
/// (or composite of observers) is behind it. Without it, a composite would hand the missing receipt
/// to its first member and fail wherever that member happened to dereference it, after earlier
/// members had already been told.
/// </summary>
internal sealed class GuardedDeliveryObserver : Decorator<IDeliveryObserver>, IDeliveryObserver
{
    /// <summary>How many deliveries this observer has been told about, whether or not it coped.</summary>
    private int _told;

    /// <summary>How many of those deliveries it failed on.</summary>
    private int _failed;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The observer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedDeliveryObserver(IDeliveryObserver inner) : base(inner)
    {
    }

    /// <summary>Wraps an observer so receipts are checked before it sees them.</summary>
    /// <param name="observer">The observer to guard.</param>
    /// <returns>An observer that refuses a missing receipt and otherwise tells <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static GuardedDeliveryObserver Over(IDeliveryObserver observer) => new(observer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="receipt"/> is <see langword="null"/>.</exception>
    /// <exception cref="DeliveryObserverException">The observer, or a layer around it, failed, other than fatally or by being cancelled.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        if (receipt is null)
        {
            throw Absence.Cannot(TypeNames.Of(Inner), "be told about", "receipt", nameof(receipt));
        }

        var sequence = Interlocked.Increment(ref _told);
        try
        {
            Inner.Delivered(receipt);
        }
        catch (Exception failure) when (DeliveryObserverException.Dresses(failure))
        {
            throw new DeliveryObserverException(Decorations.Through(Inner)[^1], receipt, sequence, Interlocked.Increment(ref _failed) - 1, failure);
        }
    }
}
