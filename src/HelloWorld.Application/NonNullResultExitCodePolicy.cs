namespace HelloWorld.Application;

/// <summary>
/// Decorates an <see cref="IExitCodePolicy{TResult}"/> so the policy is only ever asked about a
/// real result: a missing result is a bug in the caller and fails at the policy's door, not deep
/// inside whatever the wrapped policy does with it. Written once, so each policy that needs the
/// rule composes it instead of repeating the check.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal sealed class NonNullResultExitCodePolicy<TResult> : IExitCodePolicy<TResult>
{
    /// <summary>The policy that chooses the code once the result is known to be present.</summary>
    private readonly IExitCodePolicy<TResult> _inner;

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The policy to protect.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private NonNullResultExitCodePolicy(IExitCodePolicy<TResult> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Wraps a policy so it never sees a missing result.</summary>
    /// <param name="policy">The policy to protect.</param>
    /// <returns>A policy that rejects a null result and otherwise defers to <paramref name="policy"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static NonNullResultExitCodePolicy<TResult> Over(IExitCodePolicy<TResult> policy) => new(policy);

    /// <summary>
    /// Creates the policy for the common case: one fixed exit code, reported for any result that is
    /// present. Names the pairing of <see cref="FixedExitCodePolicy{TResult}"/> and this check, so
    /// policies that need exactly that say "reporting this code" instead of stacking the two by hand.
    /// </summary>
    /// <param name="code">The exit code reported for every present result.</param>
    /// <returns>A policy that rejects a null result and otherwise reports <paramref name="code"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="code"/> is <see langword="null"/>.</exception>
    public static NonNullResultExitCodePolicy<TResult> Reporting(ExitCode code) =>
        Over(new FixedExitCodePolicy<TResult>(code));

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="result"/> is <see langword="null"/>.</exception>
    public ExitCode CodeFor(TResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return _inner.CodeFor(result);
    }
}
