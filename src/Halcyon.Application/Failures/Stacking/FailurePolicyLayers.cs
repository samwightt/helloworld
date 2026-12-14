using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Failures.Policies;

namespace Halcyon.Application.Failures.Stacking;

/// <summary>The standard layers of the failure policy stack, one named instance per concern.</summary>
internal static class FailurePolicyLayers
{
    /// <summary>The layer that refuses to handle a failure from inside the handling of one.</summary>
    public static IFailurePolicyLayer NonReentrant { get; } = new NonReentrantLayer();

    /// <summary>The layer that guards against re-entrant handling.</summary>
    private sealed class NonReentrantLayer() : Named("NonReentrant"), IFailurePolicyLayer
    {
        /// <inheritdoc />
        public IFailurePolicy Wrap(IFailurePolicy inner) => NonReentrantFailurePolicy.Over(inner);
    }

    /// <summary>The layer that turns a policy answering no exit code into a named failure.</summary>
    public static IFailurePolicyLayer Checked { get; } = new CheckedLayer();

    /// <summary>The layer that refuses a missing failure before any policy starts.</summary>
    public static IFailurePolicyLayer Guarded { get; } = new GuardedLayer();

    /// <summary>The layer that checks the codes policies answer.</summary>
    private sealed class CheckedLayer() : Named("Checked"), IFailurePolicyLayer
    {
        /// <inheritdoc />
        public IFailurePolicy Wrap(IFailurePolicy inner) => CheckedFailurePolicy.Over(inner);
    }

    /// <summary>The layer that guards against missing failures.</summary>
    private sealed class GuardedLayer() : Named("Guarded"), IFailurePolicyLayer
    {
        /// <inheritdoc />
        public IFailurePolicy Wrap(IFailurePolicy inner) => GuardedFailurePolicy.Over(inner);
    }
}
