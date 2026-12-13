using HelloWorld.Application;

namespace HelloWorld.Composition;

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
    public static ExitCode Run() => ApplicationHost.Console().Run();
}
