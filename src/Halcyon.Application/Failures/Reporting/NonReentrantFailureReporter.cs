using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Failures.Reporting;

/// <summary>
/// Decorates an <see cref="IFailureReporter"/> so a failure raised while a failure is being
/// reported is not reported again from inside the report. A reporter that writes to a broken
/// stream fails, and whatever handles that failure may try to report it through the same
/// reporter; without this layer the report of a failed report would recurse until the stack
/// overflowed, hiding the original failure. With it the loop is named and released by the shared
/// <see cref="ReentryGuard"/>.
/// </summary>
internal sealed class NonReentrantFailureReporter : Decorator<IFailureReporter>, IFailureReporter
{
    /// <summary>The breach of a failure reported from inside the report of a failure.</summary>
    private static readonly Breach Reentered = Breach.WhileBusy("failure reporter", "to report", "reporting");

    /// <summary>Refuses a report started while another is in progress.</summary>
    private readonly ReentryGuard _guard;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The reporter to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonReentrantFailureReporter(IFailureReporter inner) : base(inner)
    {
        _guard = ReentryGuard.Beneath(Reentered, inner);
    }

    /// <summary>Wraps a reporter so it cannot be re-entered.</summary>
    /// <param name="reporter">The reporter to guard.</param>
    /// <returns>A reporter that reports one failure at a time per call chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reporter"/> is <see langword="null"/>.</exception>
    public static NonReentrantFailureReporter Over(IFailureReporter reporter) => new(reporter);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">A failure is already being reported.</exception>
    public void Report(Exception failure) =>
        _guard.Compute((Inner, failure), static state => { state.Inner.Report(state.failure); return true; });
}
