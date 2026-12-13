namespace HelloWorld.Application;

/// <summary>
/// The exit code policy for a delivery: a receipt exists only because the greeting was written,
/// so any receipt means success. Deriving the code from the receipt, rather than hard-coding it
/// in the application, ties "the process succeeded" to the fact that a delivery happened.
/// </summary>
internal sealed class DeliveryExitCodePolicy : IExitCodePolicy<DeliveryReceipt>
{
    /// <summary>Reports the delivered code for any receipt, and rejects a missing one.</summary>
    private readonly IExitCodePolicy<DeliveryReceipt> _policy;

    /// <summary>Creates the policy reporting <see cref="ExitCode.Success"/> for a delivery.</summary>
    public DeliveryExitCodePolicy() : this(ExitCode.Success)
    {
    }

    /// <summary>Creates a policy reporting the given code for a delivery.</summary>
    /// <param name="delivered">The exit code reported when a greeting was delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="delivered"/> is <see langword="null"/>.</exception>
    public DeliveryExitCodePolicy(ExitCode delivered)
    {
        _policy = NonNullResultExitCodePolicy<DeliveryReceipt>.Over(new FixedExitCodePolicy<DeliveryReceipt>(delivered));
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="result"/> is <see langword="null"/>.</exception>
    public ExitCode CodeFor(DeliveryReceipt result) => _policy.CodeFor(result);
}
