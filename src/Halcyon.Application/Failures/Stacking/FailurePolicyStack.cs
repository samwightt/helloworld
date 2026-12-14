using Halcyon.Application.Failures.Policies;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.Failures.Stacking;

/// <summary>
/// Assembles the production layers around a failure policy, in one place, like the application's
/// other stacks: the standard layers are folded innermost first, so a missing failure is refused
/// before the code check and before any policy behind them. The failure handling application asks
/// for "a policy, made safe" instead of choosing decorators itself.
/// </summary>
internal static class FailurePolicyStack
{
    /// <summary>The standard layers, innermost first; the order is the stack's one rule and is stated here once.</summary>
    private static readonly Chain<IFailurePolicyLayer> Layers =
        Chain<IFailurePolicyLayer>.Of([FailurePolicyLayers.Checked, FailurePolicyLayers.NonReentrant, FailurePolicyLayers.Guarded])
            .ValidatorInnermost(FailurePolicyLayers.Checked)
            .DistinctLayerTypes()
            .ArgumentGuardOutermost(FailurePolicyLayers.Guarded);

    /// <summary>Wraps a policy in the standard layers.</summary>
    /// <param name="policy">The policy to make safe.</param>
    /// <returns>A policy that refuses missing failures and verifies the code <paramref name="policy"/> answers.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static IFailurePolicy Safe(IFailurePolicy policy) =>
        Layers.WrappedOnce<IFailurePolicy, GuardedFailurePolicy>(Argument.NotNull(policy, typeof(FailurePolicyStack)), static (inner, layer) => layer.Wrap(inner));
}
