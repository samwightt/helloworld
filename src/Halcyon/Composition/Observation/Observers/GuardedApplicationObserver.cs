using Halcyon.Domain.Text;
using Halcyon.Composition.Observation;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// Decorates an <see cref="IApplicationObserver"/> so a missing outcome is refused before any
/// observer is told about it, with the same <see cref="ArgumentNullException"/> whichever observer
/// (or composite of observers) is behind it. Without it a composite would hand the missing exit
/// code to its first member and fail wherever that member dereferenced it, after earlier members had
/// already been told the application finished.
/// </summary>
internal sealed class GuardedApplicationObserver : Decorator<IApplicationObserver>, IApplicationObserver
{
    /// <summary>How many notifications this observer has been sent, whether or not they succeeded.</summary>
    private int _told;

    /// <summary>How many of those notifications failed.</summary>
    private int _failed;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The observer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedApplicationObserver(IApplicationObserver inner) : base(inner)
    {
    }

    /// <summary>Wraps an observer so outcomes are checked before it sees them.</summary>
    /// <param name="observer">The observer to guard.</param>
    /// <returns>An observer that refuses a missing outcome and otherwise tells <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="observer"/> is <see langword="null"/>.</exception>
    public static GuardedApplicationObserver Over(IApplicationObserver observer) => new(observer);

    /// <inheritdoc />
    public void Starting() => Tell(static () => "that the run was starting", Inner.Starting);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="outcome"/> is <see langword="null"/>.</exception>
    public void Finished(ExitCode outcome)
    {
        if (outcome is null)
        {
            throw new ArgumentNullException(nameof(outcome), $"{TypeNames.Of(Inner)} cannot be told a run finished without an exit code.");
        }

        Tell(() => $"that the run finished with {outcome.Describe()}", () => Inner.Finished(outcome));
    }

    /// <summary>Tells the wrapped observer something, naming it and the news if it fails.</summary>
    /// <param name="notification">Words what is being told for a message; only called if the telling fails.</param>
    /// <param name="tell">Passes the news to the wrapped observer.</param>
    /// <exception cref="ObserverNotificationException">The observer, or a layer around it, failed, other than fatally or by being cancelled; the message names the observer at the bottom of the layers.</exception>
    private void Tell(Func<string> notification, Action tell)
    {
        var sequence = Interlocked.Increment(ref _told);
        try
        {
            tell();
        }
        catch (Exception failure) when (ObserverNotificationException.Dresses(failure))
        {
            throw new ObserverNotificationException(Decorations.Through(Inner)[^1], notification(), sequence, Interlocked.Increment(ref _failed) - 1, failure);
        }
    }
}
