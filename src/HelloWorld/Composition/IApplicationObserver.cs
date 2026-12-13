using HelloWorld.Application;

namespace HelloWorld.Composition;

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
}
