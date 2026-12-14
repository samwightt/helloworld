using System.Text;

namespace Halcyon.Output.Formatting;

/// <summary>
/// The text of a header or footer, which may count what was printed: <c>{count}</c> is the number of
/// greetings in a round, <c>{rounds}</c> how many rounds are printed and <c>{total}</c> the number of
/// greetings printed altogether. <c>{{</c> and <c>}}</c> write a brace.
/// </summary>
internal static class BannerText
{
    /// <summary>The placeholders a banner may use, in the order they are listed.</summary>
    public static IReadOnlyList<string> Placeholders { get; } = ["{count}", "{rounds}", "{total}"];

    /// <summary>Fills the placeholders of a banner in.</summary>
    /// <param name="text">The banner as typed.</param>
    /// <param name="greetings">How many greetings a round has.</param>
    /// <param name="rounds">How many rounds are printed.</param>
    /// <param name="filled">The banner with its placeholders replaced by numbers, when it is valid.</param>
    /// <param name="problem">A sentence saying what is wrong with the text, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every brace in the text starts a known placeholder or is doubled.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryFill(string text, int greetings, int rounds, out string filled, out string? problem)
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
                var number = placeholder switch
                {
                    "{count}" => greetings,
                    "{rounds}" => rounds,
                    "{total}" => greetings * rounds,
                    _ => -1,
                };
                if (number < 0)
                {
                    problem = $"{placeholder} is not a placeholder; use {string.Join(", ", Placeholders)}, or {{{{ and }}}} for braces.";
                    return false;
                }

                result.Append(number);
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
