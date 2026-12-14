using Halcyon.Application.ExitCodes;
namespace Halcyon.Application.ExitCodes.Rules;

/// <summary>
/// One link in the chain that decides an exit code (Chain of Responsibility): it either claims a
/// result by naming the code for it, or declines and leaves the decision to the next rule. Each
/// rule is one reason for an exit code, so "what makes a run end with this code" is a named object
/// instead of a branch inside a policy.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal interface IExitCodeRule<in TResult>
{
    /// <summary>Decides the exit code for a result, if this rule applies to it.</summary>
    /// <param name="result">What the command produced.</param>
    /// <returns>The exit code this rule chooses, or <see langword="null"/> to defer to the next rule.</returns>
    ExitCode? Decide(TResult result);

    /// <summary>
    /// Whether this rule claims every result, so that any rule after it could never run. A rule that
    /// is conditional, or does not know, leaves this at its default.
    /// </summary>
    bool AlwaysDecides => false;

    /// <summary>Says why the rule did not decide a result, for the message of a policy no rule could decide for.</summary>
    /// <param name="result">The result the rule declined.</param>
    /// <returns>The reason, or <see langword="null"/> when the rule can give none (the default).</returns>
    string? WhyNot(TResult result) => null;
}
