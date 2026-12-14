using Halcyon.Composition.Support;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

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
    /// <param name="cause">What the observer threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ObserverNotificationException(object observer, string notification, Exception cause)
        : base($"The observer {TypeNames.Of(Require.NotNull(observer))} failed when told {Require.NotNull(notification)}", Require.NotNull(cause))
    {
        ObserverName = TypeNames.Of(observer);
        Notification = notification;
    }

    /// <summary>The readable type name of the observer that failed.</summary>
    public string ObserverName { get; }

    /// <summary>What the observer was being told.</summary>
    public string Notification { get; }

    /// <summary>Decides whether a failure from an observer is worth naming the observer for.</summary>
    /// <param name="failure">What the observer threw.</param>
    /// <returns><see langword="false"/> for a failure already named, a fatal failure or a cancellation; otherwise <see langword="true"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses(Exception failure) =>
        Require.NotNull(failure) is not ObserverNotificationException
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure);
}
