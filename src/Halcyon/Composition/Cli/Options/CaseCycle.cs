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

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var caseNames))
        {
            problem = $"{CommandLine.CaseCycleOption} has an empty case in its list.";
            return false;
        }

        var read = new List<Func<string, string>>();
        foreach (var caseName in caseNames)
        {
            if (!GreetingCases.TryFind(caseName, out var rule))
            {
                problem = $"Unknown case '{caseName}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.";
                return false;
            }

            read.Add(rule);
        }

        cycle = read;
        return true;
    }
}
