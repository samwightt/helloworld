using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--case-for</c>: <c>name=case</c> pairs saying which people's names are written in which letter case.</summary>
internal static class CaseOverrides
{
    /// <summary>Reads the pairs and turns each case name into its rewriting rule.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=upper,Grace=title</c>.</param>
    /// <param name="own">Each person with the rule of their case, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=case</c> and every case is known.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, Func<string, string>>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.CaseForOption, "name=case", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, Func<string, string>>>();
        foreach (var (name, caseName) in pairs)
        {
            if (!GreetingCases.TryFind(caseName, out var rule))
            {
                problem = $"Unknown case '{caseName}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, rule));
        }

        own = read;
        return true;
    }
}
