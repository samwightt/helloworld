using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--language-for</c>: <c>name=language</c> pairs saying which people are greeted in which language.</summary>
internal static class LanguageOverrides
{
    /// <summary>Reads the pairs and turns each language into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=french,Grace=german</c>.</param>
    /// <param name="recase">The letter-case rule (<c>--case</c>) the salutations are written in.</param>
    /// <param name="own">Each person with the salutation of their language, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=language</c> and every language is known.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        own = [];
        if (!PairList.TryRead(text, CommandLine.LanguageForOption, "name=language", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, Salutation>>();
        foreach (var (name, language) in pairs)
        {
            if (!Languages.TryFind(language, out var word))
            {
                problem = $"Unknown language '{language}'. Choose one of: {string.Join(", ", Languages.Names)}.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, new Salutation(recase(word))));
        }

        own = read;
        return true;
    }
}
