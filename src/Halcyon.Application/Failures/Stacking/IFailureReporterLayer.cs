using Halcyon.Application.Failures.Reporting;

namespace Halcyon.Application.Failures.Stacking;

/// <summary>
/// One layer of the standard failure reporter stack (a Strategy for how to wrap a reporter): adds a
/// single concern around the reporter beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="FailureReporterStack"/> alone.
/// </summary>
internal interface IFailureReporterLayer
{
    /// <summary>Wraps a reporter with this layer's concern.</summary>
    /// <param name="inner">The reporter beneath this layer.</param>
    /// <returns>A reporter that tells <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IFailureReporter Wrap(IFailureReporter inner);
}
