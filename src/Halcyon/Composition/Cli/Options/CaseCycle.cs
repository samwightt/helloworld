using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--case-cycle</c>: a comma-separated list of letter cases handed out to the people greeted in turn, for writing their names.</summary>
internal static class CaseCycle
{
    /// <summary>Reads the list and turns each case name into its rewriting rule.</summary>
    /// <param name="text">What the user typed, such as <c>upper,lower,title</c>.</param>
    /// <param name="cycle">The rules, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every case is known.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<Func<string, string>> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        return EntryList.TryRead(text, CommandLine.CaseCycleOption, "case", (string caseName, out Func<string, string> rule, out string? failure) =>
        {
            failure = null;
            if (GreetingCases.TryFind(caseName, out rule!))
            {
                return true;
            }

            failure = $"Unknown case '{caseName}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.";
            return false;
        }, out cycle, out problem);
    }
}
