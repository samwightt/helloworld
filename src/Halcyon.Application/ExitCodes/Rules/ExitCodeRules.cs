using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Rules;
using Halcyon.Domain.Patterns.Diagnostics;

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
    private sealed class AlwaysRule<TResult>(ExitCode code) : IExitCodeRule<TResult>, IExplained
    {
        /// <inheritdoc />
        public ExitCode? Decide(TResult result) => code;

        /// <summary>An "always" rule claims every result.</summary>
        public bool AlwaysDecides => true;

        /// <inheritdoc />
        public string Explain() => $"Always {code.Describe()}";
    }

    /// <summary>Makes a rule that decides an exit code only for results that meet a condition.</summary>
    /// <typeparam name="TResult">The type of result the rule judges.</typeparam>
    /// <param name="condition">What a result must satisfy for the rule to decide; a result that fails it is left to later rules.</param>
    /// <param name="code">The exit code decided for a qualifying result.</param>
    /// <returns>A rule that answers <paramref name="code"/> when <paramref name="condition"/> holds and declines otherwise.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> or <paramref name="code"/> is <see langword="null"/>.</exception>
    public static IExitCodeRule<TResult> When<TResult>(Specification<TResult> condition, ExitCode code) =>
        new WhenRule<TResult>(Argument.NotNull(condition), Argument.NotNull(code));

    /// <summary>A rule that decides a fixed exit code for results that satisfy a specification.</summary>
    /// <typeparam name="TResult">The type of result the rule judges.</typeparam>
    private sealed class WhenRule<TResult>(Specification<TResult> condition, ExitCode code) : IExitCodeRule<TResult>, IExplained
    {
        /// <inheritdoc />
        public ExitCode? Decide(TResult result) => condition.IsSatisfiedBy(result) ? code : null;

        /// <inheritdoc />
        public string? WhyNot(TResult result)
        {
            var unmet = condition.Unmet(result);
            return unmet.Count == 0 ? null : $"{string.Join(" and ", unmet)} not met";
        }

        public string Explain() => $"When {condition.Name}: {code.Describe()}";
    }
}
