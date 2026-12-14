using Halcyon.Composition.Observation.Stacking;
using Halcyon.Composition.Observation;
using Halcyon.Application.Stacking;
using Halcyon.Composition.Support;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Observation.Running;

/// <summary>
/// Decorates an <see cref="IApplication"/> so an <see cref="IApplicationObserver"/> hears when it
/// starts and, if it completes, how it finished. Keeps the observation protocol in one decorator
/// rather than inside whatever runs the application, so any code that runs an application can
/// be observed by wrapping it.
/// </summary>
internal sealed class ObservedApplication : ApplicationDecorator
{
    /// <summary>Told when the application starts and finishes.</summary>
    private readonly IApplicationObserver _observer;

    /// <summary>Creates a decorator that reports the application's lifecycle to an observer.</summary>
    /// <param name="inner">The application to run.</param>
    /// <param name="observer">Told when the application starts and finishes.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ObservedApplication(IApplication inner, IApplicationObserver observer) : base(inner)
    {
        _observer = ApplicationObserverStack.Safe(observer);
    }

    /// <summary>
    /// Puts an application under observation: the named way to say "run this, and tell that observer",
    /// so callers read as vocabulary rather than construction (like <c>FailureHandlingApplication.Guard</c>).
    /// </summary>
    /// <param name="application">The application to observe.</param>
    /// <param name="observer">Told when the application starts and finishes.</param>
    /// <returns>An application that reports its lifecycle to <paramref name="observer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ObservedApplication Observe(IApplication application, IApplicationObserver observer) =>
        new(application, observer);

    /// <summary>
    /// Tells the observer the application is starting, runs it, then tells the observer the outcome.
    /// If the application throws, the exception propagates and the observer is not told it finished.
    /// </summary>
    /// <returns>The inner application's outcome, unchanged.</returns>
    public override ExitCode Run()
    {
        return _observer.Observe(Inner);
    }
}
