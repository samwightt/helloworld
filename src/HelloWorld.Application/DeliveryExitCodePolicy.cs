namespace HelloWorld.Application;

/// <summary>
/// The exit code policy for a delivery: a receipt exists only because the greeting was written,
/// so any receipt means success. Deriving the code from the receipt, rather than hard-coding it
/// in the application, ties "the process succeeded" to the fact that a delivery happened.
/// </summary>
internal sealed class DeliveryExitCodePolicy : IExitCodePolicy<DeliveryReceipt>
{
    /// <summary>The exit code reported for a delivered greeting.</summary>
    private readonly ExitCode _delivered;

    /// <summary>Creates the policy reporting <see cref="ExitCode.Success"/> for a delivery.</summary>
    public DeliveryExitCodePolicy() : this(ExitCode.Success)
    {
    }

    /// <summary>Creates a policy reporting the given code for a delivery.</summary>
    /// <param name="delivered">The exit code reported when a greeting was delivered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="delivered"/> is <see langword="null"/>.</exception>
    public DeliveryExitCodePolicy(ExitCode delivered)
    {
        ArgumentNullException.ThrowIfNull(delivered);
        _delivered = delivered;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="result"/> is <see langword="null"/>.</exception>
    public ExitCode CodeFor(DeliveryReceipt result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return _delivered;
    }
}
