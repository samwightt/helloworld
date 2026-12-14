using Halcyon.Composition.Observation;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Observation.Observers;

/// <summary>
/// The observer that observes nothing (the Null Object): the default for a host, so the host
/// always has an observer to call and never branches on "is anyone listening?".
/// </summary>
internal sealed class NullApplicationObserver : IApplicationObserver
{
    /// <summary>The one instance; it has no state.</summary>
    public static NullApplicationObserver Instance { get; } = new();

    /// <summary>Creates the observer; private so <see cref="Instance"/> is the only one.</summary>
    private NullApplicationObserver()
    {
    }

    /// <inheritdoc />
    public void Starting()
    {
    }

    /// <inheritdoc />
    public void Finished(ExitCode outcome)
    {
    }
}
