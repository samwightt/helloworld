namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an unhandled exception becomes a
/// hand-off to an <see cref="IFailurePolicy"/> (by default one that reports to an
/// <see cref="IFailureReporter"/> and ends with <see cref="ExitCode.Failure"/>) rather than a crash.
/// </summary>
internal sealed class FailureReportingApplication : IApplication
{
    /// <summary>The application being protected.</summary>
    private readonly IApplication _inner;

    /// <summary>Decides what to do, and how to end, when the inner application fails.</summary>
    private readonly IFailurePolicy _policy;

    /// <summary>Creates a decorator that reports failures and fails with <see cref="ExitCode.Failure"/>.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="reporter">Told about any failure.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailureReporter reporter)
        : this(inner, new ReportingFailurePolicy(reporter))
    {
    }

    /// <summary>Creates a decorator that reports failures and fails with the given code.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="reporter">Told about any failure.</param>
    /// <param name="failureCode">The outcome to return when the inner application throws.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailureReporter reporter, ExitCode failureCode)
        : this(inner, new ReportingFailurePolicy(reporter, failureCode))
    {
    }

    /// <summary>Creates a decorator that hands failures to the given policy.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="policy">Decides how a failure is handled and what outcome it ends with.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, IFailurePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(policy);
        _inner = inner;
        _policy = policy;
    }

    /// <summary>Runs the inner application; if it throws, lets the failure policy handle it.</summary>
    /// <returns>The inner application's code, or the failure policy's outcome if it threw.</returns>
    public ExitCode Run()
    {
        try
        {
            return _inner.Run();
        }
        catch (Exception exception)
        {
            return _policy.Handle(exception);
        }
    }
}
