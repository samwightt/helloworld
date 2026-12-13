namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an unhandled exception becomes a
/// report to an <see cref="IFailureReporter"/> and a failure <see cref="ExitCode"/>
/// (by default <see cref="ExitCode.Failure"/>) rather than a crash.
/// </summary>
internal sealed class FailureReportingApplication : IApplication
{
    /// <summary>The application being protected.</summary>
    private readonly IApplication _inner;

    /// <summary>Told about any failure of the inner application.</summary>
    private readonly IFailureReporter _reporter;

    /// <summary>The outcome returned when the inner application fails.</summary>
    private readonly ExitCode _failureCode;

    /// <summary>Creates a decorator around the given application that fails with <see cref="ExitCode.Failure"/>.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="reporter">Told about any failure.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailureReporter reporter)
        : this(inner, reporter, ExitCode.Failure)
    {
    }

    /// <summary>Creates a decorator around the given application that fails with the given code.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="reporter">Told about any failure.</param>
    /// <param name="failureCode">The outcome to return when the inner application throws.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailureReporter reporter, ExitCode failureCode)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(reporter);
        ArgumentNullException.ThrowIfNull(failureCode);
        _inner = inner;
        _reporter = reporter;
        _failureCode = failureCode;
    }

    /// <summary>Runs the inner application; if it throws, reports the failure and fails.</summary>
    /// <returns>The inner application's code, or the configured failure code if it threw.</returns>
    public ExitCode Run()
    {
        try
        {
            return _inner.Run();
        }
        catch (Exception exception)
        {
            _reporter.Report(exception);
            return _failureCode;
        }
    }
}
