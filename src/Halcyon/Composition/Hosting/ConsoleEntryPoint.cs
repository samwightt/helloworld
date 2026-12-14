using Halcyon.Composition.Support;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// The process entry logic as a class rather than top-level statements: starts the console host
/// and returns the outcome. Top-level code cannot be called from a test, so moving it here
/// makes "what the executable does when run" directly testable, end to end, against redirected
/// console streams.
/// </summary>
internal static class ConsoleEntryPoint
{
    /// <summary>Builds the console application on the real standard streams and runs it.</summary>
    /// <returns>The application's outcome, which becomes the process exit code.</returns>
    public static ExitCode Run() => Run(ApplicationHost.Console());

    /// <summary>
    /// Runs the application of a given host. The seam the parameterless <see cref="Run()"/> goes
    /// through, so the entry logic can be exercised with any host (a fake, a differently wired
    /// one) without touching the real console.
    /// </summary>
    /// <param name="host">The host whose application is run.</param>
    /// <returns>The application's outcome, which becomes the process exit code.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="host"/> is <see langword="null"/>.</exception>
    public static ExitCode Run(ApplicationHost host)
    {
        if (host is null)
        {
            throw new ArgumentNullException(nameof(host), "The console entry point has no application host to run.");
        }

        return host.Run();
    }
}
