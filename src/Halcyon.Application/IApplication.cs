using Halcyon.Application.ExitCodes;

namespace Halcyon.Application;

/// <summary>A runnable unit of work; what the entry point depends on.</summary>
public interface IApplication
{
    /// <summary>Executes the application's work to completion.</summary>
    /// <returns>The outcome, to be used as the process exit code.</returns>
    ExitCode Run();
}
