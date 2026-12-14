namespace Halcyon.Application.Commands;

/// <summary>
/// What the policy deciding a command's exit code failed with, named so a failure at the very end of
/// a run says what was being decided and by whom, not just what went wrong.
/// </summary>
internal sealed class CommandOutcomeException : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="policy">The readable name of the policy that failed.</param>
    /// <param name="resultType">The readable name of the kind of result it was deciding on.</param>
    /// <param name="cause">What the policy threw.</param>
    /// <param name="reason">The cause worded on one line.</param>
    public CommandOutcomeException(string policy, string resultType, Exception cause, string reason)
        : base($"The exit code policy {policy} could not choose a code for a {resultType} result: {reason}", cause)
    {
        Policy = policy;
        ResultType = resultType;
    }

    /// <summary>The readable name of the policy that failed.</summary>
    public string Policy { get; }

    /// <summary>The readable name of the kind of result being decided on.</summary>
    public string ResultType { get; }
}
