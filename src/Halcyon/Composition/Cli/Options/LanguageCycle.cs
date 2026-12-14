using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--language-cycle</c>: a comma-separated list of languages handed out to the people greeted in turn.</summary>
internal static class LanguageCycle
{
    /// <summary>Reads the list and turns each language into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>french,german</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="cycle">The salutations, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every language is known.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var languages))
        {
            problem = $"{CommandLine.LanguageCycleOption} has an empty language in its list.";
            return false;
        }

        var read = new List<Salutation>();
        foreach (var language in languages)
        {
            if (!Languages.TryFind(language, out var word))
            {
                problem = $"Unknown language '{language}'. Choose one of: {string.Join(", ", Languages.Names)}.";
                return false;
            }

            read.Add(new Salutation(recase(word)));
        }

        cycle = read;
        return true;
    }
}
