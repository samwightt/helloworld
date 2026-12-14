using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Delivery.Observation.Decorators;

/// <summary>
/// Decorates an <see cref="IDeliveryObserver"/> so each receipt is announced to it at most once.
/// A receipt is the proof of one delivery, so announcing the same receipt twice would make an
/// observer count a delivery that happened once (twice in a tally, twice in an audit trail). The
/// receipts already seen are remembered by identity, not by value: two deliveries of an equal
/// greeting issue equal receipts, and both must still be announced.
/// </summary>
internal sealed class OnceOnlyDeliveryObserver : Decorator<IDeliveryObserver>, IDeliveryObserver
{
    /// <summary>The receipts announced so far, compared by reference.</summary>
    private readonly HashSet<DeliveryReceipt> _announced = new(ReferenceEqualityComparer.Instance);

    /// <summary>The announced receipts in the order they came, so the oldest can be forgotten once there are too many.</summary>
    private readonly Queue<DeliveryReceipt> _order = new();

    /// <summary>How many distinct receipts have been accepted so far; only touched inside <see cref="_gate"/>.</summary>
    private long _accepted;

    /// <summary>The most receipts remembered; an observer that outlives this many deliveries forgets the oldest rather than growing for ever.</summary>
    public const int MostRemembered = 64;

    /// <summary>How many of the latest receipts a refusal lists.</summary>
    private const int RecentListed = 3;

    /// <summary>Makes announcing a receipt and remembering it one step.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(OnceOnlyDeliveryObserver));

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The observer to protect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private OnceOnlyDeliveryObserver(IDeliveryObserver inner) : base(inner)
    {
    }

    /// <summary>Wraps an observer so no receipt reaches it twice.</summary>
    /// <param name="observer">The observer to protect.</param>
    /// <returns>An observer that forwards each distinct receipt once.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static OnceOnlyDeliveryObserver Over(IDeliveryObserver observer) => new(observer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The receipt has already been announced to this observer.</exception>
    public void Delivered(DeliveryReceipt receipt)
    {
        if (receipt is null)
        {
            throw new ArgumentNullException(nameof(receipt), $"{TypeNames.Of(Inner)} cannot be told about a missing receipt, so it cannot be recorded as announced.");
        }

        if (_gate.Compute(receipt, Remember) is { } recent)
        {
            throw Breach.Of(
                $"A delivery receipt may be announced to an observer once, but the {receipt.Describe()} " +
                $"has already been announced to {TypeNames.Of(Inner)}. Latest announced: {recent}. " +
                $"{Counted(Volatile.Read(ref _accepted))} announced so far.").ToException();
        }

        Inner.Delivered(receipt);
    }

    /// <summary>Remembers a receipt, forgetting the oldest if there are now too many; runs inside the gate.</summary>
    /// <param name="receipt">The receipt being announced.</param>
    /// <returns><see langword="null"/> when the receipt is new; otherwise the descriptions of the latest receipts announced, for the refusal.</returns>
    private string? Remember(DeliveryReceipt receipt)
    {
        if (!_announced.Add(receipt))
        {
            return Latest();
        }

        _accepted++;
        _order.Enqueue(receipt);
        if (_order.Count > MostRemembered)
        {
            _announced.Remove(_order.Dequeue());
        }

        return null;
    }

    /// <summary>Lists the latest receipts announced, newest last; runs inside the gate.</summary>
    /// <returns>The descriptions of up to a few of the most recently announced receipts, joined with commas.</returns>
    /// <summary>Counts receipts for the message, in words a reader can take in.</summary>
    /// <param name="accepted">How many distinct receipts were accepted.</param>
    /// <returns>"1 receipt" or "N receipts".</returns>
    private static string Counted(long accepted) => accepted == 1 ? "1 receipt" : $"{accepted} receipts";

    private string Latest()
    {
        var recent = _order.TakeLast(RecentListed);
        return string.Join(", ", recent.Select(static announced => announced.Describe()));
    }
}
