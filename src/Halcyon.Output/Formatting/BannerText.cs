using System.Text;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Formatting;

/// <summary>
/// The text of a header or footer, which may count what was printed: <c>{count}</c> is the number of
/// greetings in a round, <c>{rounds}</c> how many rounds are printed and <c>{total}</c> the number of
/// greetings printed altogether; <c>{first}</c> and <c>{last}</c> are the first and last person greeted <c>{names}</c> lists everyone greeted, separated by commas, <c>{upper}</c> lists them in capitals, <c>{sorted}</c> lists everyone greeted alphabetically whatever order they were greeted in, <c>{initials}</c> is their first letters run together in upper case, <c>{letters}</c> counts the characters in all the names, and <c>{longest}</c> and <c>{shortest}</c> are the longest and shortest names (the first of equal length), <c>{words}</c> counts the words in all the names, <c>{earliest}</c> and <c>{latest}</c> are the names that come first and last alphabetically, <c>{distinct}</c> counts the different names, ignoring case, <c>{palindromes}</c> counts the names that read the same backwards, <c>{middle}</c> is the one in the middle of the list (the earlier of the two when there is an even number), <c>{round}</c> (only in a round header, footer or divider) is the number of the round about to be printed, <c>{reversed}</c> lists everyone greeted from last to first, <c>{vowels}</c> counts the vowels (a, e, i, o, u) in all the names, <c>{consonants}</c> counts the other letters, <c>{average}</c> is the average name length to one decimal place.
/// <c>{{</c> and <c>}}</c> write a brace.
/// </summary>
internal static class BannerText
{
    /// <summary>What a banner can say about the run.</summary>
    /// <param name="Greetings">How many greetings a round has.</param>
    /// <param name="Rounds">How many rounds are printed.</param>
    /// <param name="First">The first person greeted, as greeted.</param>
    /// <param name="Last">The last person greeted, as greeted.</param>
    /// <param name="Names">Everyone greeted, as greeted, in order.</param>
    /// <param name="Round">Which round is about to be printed, from 1; 0 for the header and footer, which belong to no round.</param>
    public readonly record struct Facts(int Greetings, int Rounds, string First, string Last, IReadOnlyList<string> Names, int Round = 0);

    /// <summary>The placeholders and what each says, in the order they are listed.</summary>
    private static readonly (string Placeholder, Func<Facts, string> Value)[] Known =
    [
        ("{count}", facts => facts.Greetings.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{rounds}", facts => facts.Rounds.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{total}", facts => (facts.Greetings * facts.Rounds).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{first}", facts => facts.First),
        ("{last}", facts => facts.Last),
        ("{names}", facts => string.Join(", ", facts.Names)),
        ("{upper}", facts => string.Join(", ", facts.Names.Select(name => name.ToUpperInvariant()))),
        ("{sorted}", facts => string.Join(", ", facts.Names.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))),
        ("{initials}", facts => string.Concat(facts.Names.Select(name => name.Length == 0 ? "" : char.ToUpperInvariant(name[0]).ToString()))),
        ("{letters}", facts => facts.Names.Sum(name => name.Length).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{words}", facts => facts.Names.Sum(name => name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{longest}", facts => facts.Names.Count == 0 ? "" : facts.Names.MaxBy(name => name.Length)!),
        ("{shortest}", facts => facts.Names.Count == 0 ? "" : facts.Names.MinBy(name => name.Length)!),
        ("{earliest}", facts => facts.Names.Count == 0 ? "" : facts.Names.MinBy(name => name, StringComparer.OrdinalIgnoreCase)!),
        ("{latest}", facts => facts.Names.Count == 0 ? "" : facts.Names.MaxBy(name => name, StringComparer.OrdinalIgnoreCase)!),
        ("{distinct}", facts => facts.Names.Distinct(StringComparer.OrdinalIgnoreCase).Count().ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{palindromes}", facts => facts.Names.Count(Palindromes.Is).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{middle}", facts => facts.Names.Count == 0 ? "" : facts.Names[(facts.Names.Count - 1) / 2]),
        ("{reversed}", facts => string.Join(", ", facts.Names.Reverse())),
        ("{vowels}", facts => facts.Names.Sum(name => Vowels.Count(name)).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{consonants}", facts => facts.Names.Sum(name => Vowels.CountConsonants(name)).ToString(System.Globalization.CultureInfo.InvariantCulture)),
        ("{average}", facts => (facts.Names.Count == 0 ? 0 : facts.Names.Average(name => (double)name.Length)).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)),
        ("{round}", facts => facts.Round.ToString(System.Globalization.CultureInfo.InvariantCulture)),
    ];

    /// <summary>The placeholders a banner may use, in the order they are listed.</summary>
    public static IReadOnlyList<string> Placeholders { get; } = Known.Select(entry => entry.Placeholder).ToArray();

    /// <summary>Fills the placeholders of a banner in.</summary>
    /// <param name="text">The banner as typed.</param>
    /// <param name="facts">What the placeholders stand for.</param>
    /// <param name="filled">The banner with its placeholders replaced, when it is valid.</param>
    /// <param name="problem">A sentence saying what is wrong with the text, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every brace in the text starts a known placeholder or is doubled.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryFill(string text, Facts facts, out string filled, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        var result = new StringBuilder();
        filled = text;
        problem = null;
        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];
            if (character == '{' && index + 1 < text.Length && text[index + 1] == '{')
            {
                result.Append('{');
                index++;
            }
            else if (character == '}' && index + 1 < text.Length && text[index + 1] == '}')
            {
                result.Append('}');
                index++;
            }
            else if (character == '{')
            {
                var end = text.IndexOf('}', index);
                var placeholder = end < 0 ? text[index..] : text[index..(end + 1)];
                var known = Array.FindIndex(Known, entry => entry.Placeholder == placeholder);
                if (known < 0)
                {
                    problem = $"{placeholder} is not a placeholder; use {string.Join(", ", Placeholders)}, or {{{{ and }}}} for braces.";
                    return false;
                }

                if (placeholder == "{round}" && facts.Round == 0)
                {
                    problem = "{round} can only be used in --round-header, --round-footer and --round-divider.";
                    return false;
                }

                result.Append(Known[known].Value(facts));
                index += placeholder.Length - 1;
            }
            else if (character == '}')
            {
                problem = "a lone } needs doubling (}}) to be printed.";
                return false;
            }
            else
            {
                result.Append(character);
            }
        }

        filled = result.ToString();
        return true;
    }
}
