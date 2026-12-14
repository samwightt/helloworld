using Halcyon.Domain.Text;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.ExitCodes.Policies.Decorators;

/// <summary>
/// Decorates an <see cref="IExitCodePolicy{TResult}"/> so the policy is only ever asked about a
/// real result: a missing result is a bug in the caller and fails at the policy's door, not deep
/// inside whatever the wrapped policy does with it. Written once, so each policy that needs the
/// rule composes it instead of repeating the check.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class NonNullResultExitCodePolicy<TResult> : ExitCodePolicyDecorator<TResult>
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to protect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonNullResultExitCodePolicy(IExitCodePolicy<TResult> inner) : base(inner)
    {
    }

    /// <summary>Wraps a policy so it never sees a missing result.</summary>
    /// <param name="policy">The policy to protect.</param>
    /// <returns>A policy that rejects a null result and otherwise defers to <paramref name="policy"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static NonNullResultExitCodePolicy<TResult> Over(IExitCodePolicy<TResult> policy) => new(policy);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="result"/> is <see langword="null"/>.</exception>
    protected override TResult Vet(TResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result), $"{TypeNames.Of(Inner)} was asked for an exit code for a missing {TypeNames.Of(typeof(TResult))} result.");
        }

        return result;
    }
}
