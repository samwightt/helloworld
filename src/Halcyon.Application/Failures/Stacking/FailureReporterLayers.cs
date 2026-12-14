using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Failures.Reporting;

namespace Halcyon.Application.Failures.Stacking;

/// <summary>The standard layers of the failure reporter stack, one named instance per concern.</summary>
internal static class FailureReporterLayers
{
    /// <summary>The layer that refuses to report a failure from inside the report of one.</summary>
    public static IFailureReporterLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant reports.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IFailureReporterLayer
    {
        /// <inheritdoc />
        public IFailureReporter Wrap(IFailureReporter inner) => NonReentrantFailureReporter.Over(inner);
    }

    /// <summary>The layer that refuses a missing failure before any reporter starts.</summary>
    public static IFailureReporterLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that guards against missing failures.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IFailureReporterLayer
    {
        /// <inheritdoc />
        public IFailureReporter Wrap(IFailureReporter inner) => GuardedFailureReporter.Over(inner);
    }
}
