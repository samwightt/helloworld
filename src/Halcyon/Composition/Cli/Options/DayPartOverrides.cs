using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--time-for</c>: <c>name=when</c> pairs opening for particular people with the words of a part of the day, named (<c>night</c>) or given as an hour (<c>9</c>, <c>2pm</c>).</summary>
internal static class DayPartOverrides
{
    /// <summary>Reads the pairs and turns each part of the day into the salutation it stands for.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=night,Grace=2pm</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="own">Each person with their salutation, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=when</c> and every <c>when</c> is a known part of the day or a valid hour.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem) =>
        TryRead(text, recase, null, out own, out problem);

    /// <summary>Reads the pairs, writing each part of the day in a language's own words when it has them.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=night,Grace=2pm</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="language">The <c>--language</c> typed (name or code), or <see langword="null"/> for English.</param>
    /// <param name="own">Each person with their salutation, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=when</c> and every <c>when</c> is a known part of the day or a valid hour.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> or <paramref name="recase"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, string? language, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        own = [];
        if (!PairList.TryRead(text, CommandLine.TimeForOption, "name=when", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, Salutation>>();
        foreach (var (name, when) in pairs)
        {
            var part = when;
            if (DayParts.TryParseHour(when, out var hour))
            {
                part = DayParts.At(hour);
            }

            if (!DayParts.TryFind(part, language, out var words))
            {
                problem = $"Unknown time '{when}' for {name}. Choose one of: {string.Join(", ", DayParts.Names)}, or an hour such as 9 or 2pm.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, new Salutation(recase(words))));
        }

        own = read;
        return true;
    }
}
