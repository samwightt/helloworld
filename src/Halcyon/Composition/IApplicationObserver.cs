using Halcyon.Application;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition;

/// <summary>
/// Told about the milestones of a hosted application's run (the Observer pattern), so lifecycle
/// concerns such as diagnostics can be added without changing the host or the application.
/// </summary>
internal interface IApplicationObserver
{
    /// <summary>The application has been prepared and is about to run.</summary>
    void Starting();

    /// <summary>The application ran to completion.</summary>
    /// <param name="outcome">The exit code the application ended with.</param>
    void Finished(ExitCode outcome);

    /// <summary>
    /// Runs an application and tells this observer about it: <see cref="Starting"/> before it runs
    /// and <see cref="Finished"/> after, with the exit code it ended with. The observer knows the
    /// order of its own milestones, so the decorator that observes an application only says "observe
    /// this", and every implementation shares the one lifecycle.
    /// </summary>
    /// <param name="application">The application to run.</param>
    /// <returns>The exit code <paramref name="application"/> ended with.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the application or the observer throws propagates; <see cref="Finished"/> is not called after a failure.</exception>
    ExitCode Observe(IApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);
        Starting();
        var outcome = application.Run();
        Finished(outcome);
        return outcome;
    }
}
