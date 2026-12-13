using Halcyon.Application.ExitCodes;
namespace Halcyon.Application.ExitCodes.Rules;

/// <summary>The standard exit code rules, named so a policy reads as the reasons it lists.</summary>
internal static class ExitCodeRules
{
    /// <summary>Makes the rule that claims every result with one code, the last link of a chain that must always decide.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <param name="code">The exit code to report.</param>
    /// <returns>A rule that always answers <paramref name="code"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="code"/> is <see langword="null"/>.</exception>
    public static IExitCodeRule<TResult> Always<TResult>(ExitCode code) => new AlwaysRule<TResult>(Argument.NotNull(code));

    /// <summary>The rule that answers one code whatever the result.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <param name="code">The exit code to report.</param>
    private sealed class AlwaysRule<TResult>(ExitCode code) : IExitCodeRule<TResult>
    {
        /// <inheritdoc />
        public ExitCode? Decide(TResult result) => code;
    }
}
