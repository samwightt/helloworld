namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an unhandled exception becomes a
/// hand-off to an <see cref="IFailurePolicy"/> (by default one that reports to an
/// <see cref="IFailureReporter"/> and ends with <see cref="ExitCode.Failure"/>) rather than a crash.
/// </summary>
internal sealed class FailureHandlingApplication : IApplication
{
    /// <summary>The application being protected.</summary>
    private readonly IApplication _inner;

    /// <summary>Decides what to do, and how to end, when the inner application fails.</summary>
    private readonly IFailurePolicy _policy;

    /// <summary>Creates a decorator that hands failures to the given policy.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="policy">Decides how a failure is handled and what outcome it ends with.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FailureHandlingApplication(IApplication inner, IFailurePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(policy);
        _inner = inner;
        _policy = policy;
    }

    /// <summary>
    /// Protects an application: the named way to say "run this, but hand its failures to that policy",
    /// so callers decorate through the domain vocabulary instead of calling the constructor.
    /// </summary>
    /// <param name="application">The application to protect.</param>
    /// <param name="policy">Decides how a failure of <paramref name="application"/> is handled.</param>
    /// <returns>An application that runs <paramref name="application"/> and routes its exceptions to <paramref name="policy"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static FailureHandlingApplication Guard(IApplication application, IFailurePolicy policy) =>
        new(application, policy);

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
