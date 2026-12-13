using Halcyon.Application.ExitCodes;
namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>Decides the exit code to report from what a command produced (the Strategy pattern).</summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal interface IExitCodePolicy<in TResult>
{
    /// <summary>Chooses the exit code for a completed command.</summary>
    /// <param name="result">What the command produced.</param>
    /// <returns>The exit code to report.</returns>
    ExitCode CodeFor(TResult result);
}
