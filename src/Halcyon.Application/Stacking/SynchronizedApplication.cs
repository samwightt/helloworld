using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Application.Stacking;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Application.Stacking;

/// <summary>
/// Decorates an <see cref="IApplication"/> so runs started from different threads take turns
/// instead of overlapping: the application's collaborators (sinks, writers, observers) were each
/// made safe for one caller at a time, and nothing promised that two runs of the same application
/// would not interleave their work. The same promise the sinks and writers already make, given to the
/// object that ties them together. Placed outside <see cref="NonReentrantApplication"/>, a second
/// thread waits its turn while a run started from inside the run itself is still refused by name.
/// </summary>
internal sealed class SynchronizedApplication : ApplicationDecorator
{
    /// <summary>Makes callers take turns.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(SynchronizedApplication));

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The application to serialise.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private SynchronizedApplication(IApplication inner) : base(inner)
    {
    }

    /// <summary>Makes an application's runs take turns.</summary>
    /// <param name="application">The application to serialise.</param>
    /// <returns>An application that runs <paramref name="application"/> one run at a time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="application"/> is <see langword="null"/>.</exception>
    public static SynchronizedApplication Over(IApplication application) => new(application);

    /// <inheritdoc />
    public override ExitCode Run() => _gate.Compute(Inner, static application => application.Run());
}
