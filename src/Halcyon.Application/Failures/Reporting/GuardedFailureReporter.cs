using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.Failures.Reporting;

/// <summary>
/// Decorates an <see cref="IFailureReporter"/> so a missing failure is refused before any
/// reporter starts, as an <see cref="ArgumentNullException"/> naming the argument, whichever
/// reporter sits behind it. Reporters then state only where a failure goes, never whether one exists.
/// </summary>
internal sealed class GuardedFailureReporter : Decorator<IFailureReporter>, IFailureReporter
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The reporter to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedFailureReporter(IFailureReporter inner) : base(inner)
    {
    }

    /// <summary>Wraps a reporter so it is only told about failures that exist.</summary>
    /// <param name="reporter">The reporter to guard.</param>
    /// <returns>A reporter that tells <paramref name="reporter"/> of every failure that exists.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reporter"/> is <see langword="null"/>.</exception>
    public static GuardedFailureReporter Over(IFailureReporter reporter) => new(reporter);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public void Report(Exception failure) => Inner.Report(Argument.NotNull(failure));
}
