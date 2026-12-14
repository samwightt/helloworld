using Halcyon.Application.Failures.Reporting;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Failures.Stacking;

/// <summary>
/// Assembles the production layers around a failure reporter, in one place, like the application's
/// other stacks: the standard layers are folded innermost first. The reporting policy asks for "a
/// reporter, made safe" instead of choosing decorators itself.
/// </summary>
internal static class FailureReporterStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IFailureReporterLayer> Layers =
        Chain<IFailureReporterLayer>.Of([FailureReporterLayers.NonReentrant, FailureReporterLayers.Guarded])
            .ArgumentGuardOutermost(FailureReporterLayers.Guarded);

    /// <summary>Wraps a reporter in the standard layers.</summary>
    /// <param name="reporter">The reporter to make safe.</param>
    /// <returns>A reporter that tells <paramref name="reporter"/> only of failures that exist.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reporter"/> is <see langword="null"/>.</exception>
    public static IFailureReporter Safe(IFailureReporter reporter) =>
        Layers.WrappedOnce<IFailureReporter, GuardedFailureReporter>(Argument.NotNull(reporter, typeof(FailureReporterStack)), static (inner, layer) => layer.Wrap(inner));
}
