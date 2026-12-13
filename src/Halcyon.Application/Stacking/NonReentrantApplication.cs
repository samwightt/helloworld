using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

namespace Halcyon.Application.Stacking;

/// <summary>
/// Decorates an <see cref="IApplication"/> so it refuses to be run again while it is still running:
/// a decorator chain that loops back onto itself (an observing wrapper that runs the application it
/// observes through the host that started it) is reported by name instead of recursing until the
/// stack overflows. The flag is raised for the duration of one run and always lowered again, so a run
/// that fails does not leave the application permanently refusing to run.
/// </summary>
internal sealed class NonReentrantApplication : ApplicationDecorator
{
    /// <summary>The breach of an application asked to run from inside its own run.</summary>
    private static readonly Breach Reentered = Breach.Of("The application was asked to run while it was already running.");

    /// <summary>Whether a run is in progress.</summary>
    private bool _running;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The application to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantApplication(IApplication inner) : base(inner)
    {
    }

    /// <summary>Guards an application against re-entrant runs.</summary>
    /// <param name="application">The application to guard.</param>
    /// <returns>An application that runs <paramref name="application"/>, one run at a time on any one call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    public static NonReentrantApplication Over(IApplication application) => new(application);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A run is already in progress.</exception>
    public override ExitCode Run()
    {
        Reentered.UnlessHolds(!_running);
        _running = true;
        try
        {
            return Inner.Run();
        }
        finally
        {
            _running = false;
        }
    }
}
