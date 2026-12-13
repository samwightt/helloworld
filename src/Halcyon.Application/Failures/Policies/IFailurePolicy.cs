using Halcyon.Application.ExitCodes;

namespace Halcyon.Application.Failures.Policies;

/// <summary>Decides what happens when an application fails: who is told, and what outcome the process ends with.</summary>
public interface IFailurePolicy
{
    /// <summary>Handles a failure.</summary>
    /// <param name="failure">The exception that stopped the application.</param>
    /// <returns>The outcome the failed application should end with.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    ExitCode Handle(Exception failure);
}
