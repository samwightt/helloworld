using Halcyon.Application.Failures.Policies;

namespace Halcyon.Application.Failures.Stacking;

/// <summary>
/// One layer of the standard failure policy stack (a Strategy for how to wrap a policy): adds a
/// single concern around the policy beneath it. A layer knows what it adds but not where in the
/// stack it sits, so the order lives in <see cref="FailurePolicyStack"/> alone.
/// </summary>
internal interface IFailurePolicyLayer
{
    /// <summary>Wraps a policy with this layer's concern.</summary>
    /// <param name="inner">The policy beneath this layer.</param>
    /// <returns>A policy that decides with <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IFailurePolicy Wrap(IFailurePolicy inner);
}
