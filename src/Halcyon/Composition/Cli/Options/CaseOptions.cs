using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>The letter-case rules the user chose: one for the whole greeting, and optional ones for the names and the opening words alone.</summary>
/// <param name="Whole">The rule of <c>--case</c>, applied last to everything.</param>
/// <param name="Name">The rule of <c>--name-case</c>, applied to a name before <paramref name="Whole"/>.</param>
/// <param name="Salutation">The rule of <c>--salutation-case</c>, applied to opening words before <paramref name="Whole"/>.</param>
internal sealed record CaseRules(Func<string, string> Whole, Func<string, string> Name, Func<string, string> Salutation)
{
    /// <summary>Writes opening words the way the rules say: the salutation rule, then the whole-greeting rule.</summary>
    /// <param name="words">The opening words as chosen.</param>
    /// <returns>The rewritten words.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="words"/> is <see langword="null"/>.</exception>
    public string Opening(string words) => Whole(Salutation(words ?? throw new ArgumentNullException(nameof(words))));
}

/// <summary>Reads the letter-case options: <c>--case</c>, <c>--name-case</c> and <c>--salutation-case</c>.</summary>
internal static class CaseOptions
{
    /// <summary>Reads the case options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="rules">The rules chosen; text is left as typed for each option not given.</param>
    /// <param name="problem">A sentence saying which option named an unknown case, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every case named is known.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out CaseRules rules, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        rules = new CaseRules(AsTyped, AsTyped, AsTyped);
        if (!TryReadOne(values, CommandLine.CaseOption, out var whole, out problem)
            || !TryReadOne(values, CommandLine.NameCaseOption, out var name, out problem)
            || !TryReadOne(values, CommandLine.SalutationCaseOption, out var salutation, out problem))
        {
            return false;
        }

        rules = new CaseRules(whole, name, salutation);
        return true;
    }

    /// <summary>Leaves text as it is.</summary>
    private static string AsTyped(string text) => text;

    /// <summary>Reads one case option; only the options other than <c>--case</c> are named in the problem.</summary>
    private static bool TryReadOne(IReadOnlyDictionary<string, string> values, string option, out Func<string, string> rule, out string? problem)
    {
        rule = AsTyped;
        problem = null;
        if (!values.TryGetValue(option, out var name) || GreetingCases.TryFind(name, out rule!))
        {
            return true;
        }

        var scope = option == CommandLine.CaseOption ? "" : $" for {option}";
        problem = $"Unknown case '{name}'{scope}. Choose one of: {string.Join(", ", GreetingCases.Names)}.";
        return false;
    }
}
