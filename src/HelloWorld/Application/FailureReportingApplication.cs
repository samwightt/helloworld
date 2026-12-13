namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an unhandled exception becomes a
/// report to an <see cref="IFailureReporter"/> and <see cref="ExitCode.Failure"/> rather than a crash.
/// </summary>
internal sealed class FailureReportingApplication : IApplication
{
    /// <summary>The application being protected.</summary>
    private readonly IApplication _inner;

    /// <summary>Told about any failure of the inner application.</summary>
    private readonly IFailureReporter _reporter;

    /// <summary>Creates a decorator around the given application.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="reporter">Told about any failure.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailureReporter reporter)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(reporter);
        _inner = inner;
        _reporter = reporter;
    }

    /// <summary>Runs the inner application; if it throws, reports the failure and fails.</summary>
    /// <returns>The inner application's code, or <see cref="ExitCode.Failure"/> if it threw.</returns>
    public ExitCode Run()
    {
        try
        {
            return _inner.Run();
        }
        catch (Exception exception)
        {
            _reporter.Report(exception);
            return ExitCode.Failure;
        }
    }
}
