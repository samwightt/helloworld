using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Application.Delivery.Observation;

/// <summary>
/// A delivery observer failed while it was being told about a delivery. Names the observer at the bottom of
/// its layers and the greeting of the receipt it was given, so a failure met in the middle of a run says which
/// listener broke and on which delivery, not only what went wrong inside it.
/// </summary>
internal sealed class DeliveryObserverException : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="observer">The observer that was being told, before any layers.</param>
    /// <param name="receipt">The receipt it was told about.</param>
    /// <param name="sequence">Which delivery this observer was told about, counted from 1, so a failure says how far into the run it got.</param>
    /// <param name="earlierFailures">How many earlier deliveries this observer also failed on.</param>
    /// <param name="cause">What the observer threw.</param>
    /// <exception cref="ArgumentNullException">Any reference argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is not positive.</exception>
    public DeliveryObserverException(object observer, DeliveryReceipt receipt, int sequence, int earlierFailures, Exception cause)
        : base($"The observer {TypeNames.Of(Argument.NotNull(observer, typeof(DeliveryObserverException)))} failed when told about the delivery of {Argument.NotNull(receipt).Greeting.Describe()} (delivery {Positive(sequence)} to it{Earlier(earlierFailures)})", Argument.NotNull(cause))
    {
        Sequence = sequence;
        ObserverName = TypeNames.Of(observer);
    }

    /// <summary>The readable type name of the observer that failed.</summary>
    public string ObserverName { get; }

    /// <summary>Which delivery to the observer this was, counted from 1.</summary>
    public int Sequence { get; }

    /// <summary>Words how many earlier deliveries failed, when any did.</summary>
    /// <param name="earlierFailures">The number of earlier failures.</param>
    /// <returns>An empty string for none, otherwise ", after N earlier failure(s)".</returns>
    private static string Earlier(int earlierFailures) => earlierFailures switch
    {
        <= 0 => string.Empty,
        1 => ", after 1 earlier failure",
        _ => $", after {earlierFailures} earlier failures",
    };

    /// <summary>Checks a delivery number.</summary>
    /// <param name="sequence">The number to check.</param>
    /// <returns><paramref name="sequence"/>, known to be positive.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is not positive.</exception>
    private static int Positive(int sequence)
    {
        Bounds.Positive(sequence, "A delivery observer notification's sequence number");
        return sequence;
    }

    /// <summary>Decides whether a failure from an observer is worth naming the observer for.</summary>
    /// <param name="failure">What the observer threw.</param>
    /// <returns><see langword="false"/> for a failure already named, a fatal failure or a cancellation; otherwise <see langword="true"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses(Exception failure) =>
        Argument.NotNull(failure) is not DeliveryObserverException
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure);
}
