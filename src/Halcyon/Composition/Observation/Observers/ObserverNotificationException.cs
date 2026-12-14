using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// An observer failed while it was being told about a run. Names the observer and what it was told, so a
/// failure that surfaces in the middle of a run says which listener broke and on which notification, not
/// only what went wrong inside it.
/// </summary>
internal sealed class ObserverNotificationException : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="observer">The observer that was being told, before any layers.</param>
    /// <param name="notification">What it was being told, such as "that the run was starting".</param>
    /// <param name="sequence">Which notification to this observer it was, counted from 1, so a failure says how far into the run the observer got.</param>
    /// <param name="earlierFailures">How many earlier notifications to this observer also failed.</param>
    /// <param name="cause">What the observer threw.</param>
    /// <exception cref="ArgumentNullException">Any reference argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is not positive.</exception>
    public ObserverNotificationException(object observer, string notification, int sequence, int earlierFailures, Exception cause)
        : base($"The observer {TypeNames.Of(Require.NotNull(observer))} failed when told {Require.NotNull(notification)} (notification {Positive(sequence)} to it{Earlier(earlierFailures)})", Require.NotNull(cause))
    {
        Sequence = sequence;
        ObserverName = TypeNames.Of(observer);
        Notification = notification;
    }

    /// <summary>The readable type name of the observer that failed.</summary>
    public string ObserverName { get; }

    /// <summary>What the observer was being told.</summary>
    public string Notification { get; }

    /// <summary>Which notification to the observer this was, counted from 1.</summary>
    public int Sequence { get; }

    /// <summary>Words how many earlier notifications failed, when any did.</summary>
    /// <param name="earlierFailures">The number of earlier failures.</param>
    /// <returns>An empty string for none, otherwise ", after N earlier failure(s)".</returns>
    private static string Earlier(int earlierFailures) => earlierFailures switch
    {
        <= 0 => string.Empty,
        1 => ", after 1 earlier failure",
        _ => $", after {earlierFailures} earlier failures",
    };

    /// <summary>Checks a notification number.</summary>
    /// <param name="sequence">The number to check.</param>
    /// <returns><paramref name="sequence"/>, known to be positive.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is not positive.</exception>
    private static int Positive(int sequence)
    {
        Bounds.Positive(sequence, "An application observer notification's sequence number");
        return sequence;
    }

    /// <summary>Decides whether a failure from an observer is worth naming the observer for.</summary>
    /// <param name="failure">What the observer threw.</param>
    /// <returns><see langword="false"/> for a failure already named, a fatal failure or a cancellation; otherwise <see langword="true"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses(Exception failure) =>
        Require.NotNull(failure) is not ObserverNotificationException
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure);
}
