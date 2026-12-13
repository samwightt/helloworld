namespace Halcyon.Application.Failures.Reporting;

/// <summary>Tells someone (a log, the terminal, ...) that an application failed.</summary>
public interface IFailureReporter
{
    /// <summary>Reports the failure.</summary>
    /// <param name="failure">The exception that stopped the application.</param>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    void Report(Exception failure);
}
