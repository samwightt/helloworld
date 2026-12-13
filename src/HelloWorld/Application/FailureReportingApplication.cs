namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an unhandled exception becomes a
/// one-line error message and <see cref="ExitCode.Failure"/> rather than a crash.
/// </summary>
internal sealed class FailureReportingApplication : IApplication
{
    /// <summary>The application being protected.</summary>
    private readonly IApplication _inner;

    /// <summary>Where failure messages are written (e.g. <see cref="Console.Error"/>).</summary>
    private readonly TextWriter _error;

    /// <summary>Creates a decorator around the given application.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="error">Where to report a failure.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureReportingApplication(IApplication inner, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(error);
        _inner = inner;
        _error = error;
    }

    /// <summary>Runs the inner application; if it throws, reports the error and fails.</summary>
    /// <returns>The inner application's code, or <see cref="ExitCode.Failure"/> if it threw.</returns>
    public ExitCode Run()
    {
        try
        {
            return _inner.Run();
        }
        catch (Exception exception)
        {
            _error.WriteLine($"error: {exception.Message}");
            return ExitCode.Failure;
        }
    }
}
