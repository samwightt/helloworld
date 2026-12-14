using System.Globalization;
using System.Text;

namespace Halcyon.Domain.Generation;

/// <summary>
/// A pattern for generated strings, such as <c>user-{alpha:4}-{int:10-99}@{pick:example|test}.com</c>: literal text with
/// <c>{...}</c> generators that each produce a random piece. Parsed once, then run many times with a seeded random source.
/// </summary>
internal sealed class Pattern
{
    /// <summary>The most characters one <c>{hex:n}</c> or <c>{alpha:n}</c> may produce.</summary>
    public const int MostLength = 256;

    /// <summary>The generator names, in the order they are documented.</summary>
    public static IReadOnlyList<string> Generators { get; } = ["word", "int", "pick", "hex", "alpha"];

    private readonly List<Func<Random, string>> _parts;

    private Pattern(List<Func<Random, string>> parts) => _parts = parts;

    /// <summary>Reads a pattern.</summary>
    /// <param name="text">The pattern. <c>{word}</c> is a lorem word, <c>{int:a-b}</c> a whole number from a to b, <c>{pick:x|y|z}</c> one of the choices,
    /// <c>{hex:n}</c> n hexadecimal digits, <c>{alpha:n}</c> n lower-case letters; <c>{{</c> and <c>}}</c> are literal braces.</param>
    /// <returns>The pattern.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">The pattern has an unclosed or stray brace, an unknown generator, or a bad argument; the message says which and where.</exception>
    public static Pattern Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = new List<Func<Random, string>>();
        var literal = new StringBuilder();
        for (var index = 0; index < text.Length; index++)
        {
            var c = text[index];
            if ((c == '{' || c == '}') && index + 1 < text.Length && text[index + 1] == c)
            {
                literal.Append(c);
                index++;
            }
            else if (c == '}')
            {
                throw new FormatException($"Unexpected '}}' at position {index + 1}; write '}}}}' for a literal brace.");
            }
            else if (c == '{')
            {
                var close = text.IndexOf('}', index);
                if (close < 0)
                {
                    throw new FormatException($"The '{{' at position {index + 1} is never closed; write '{{{{' for a literal brace.");
                }

                FlushLiteral(parts, literal);
                parts.Add(Generator(text[(index + 1)..close], index + 1));
                index = close;
            }
            else
            {
                literal.Append(c);
            }
        }

        FlushLiteral(parts, literal);
        return new Pattern(parts);
    }

    /// <summary>Makes one string.</summary>
    /// <param name="random">The source of randomness; seed it for repeatable results.</param>
    /// <returns>The literal text with every generator replaced by what it made.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random"/> is <see langword="null"/>.</exception>
    public string Generate(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var result = new StringBuilder();
        foreach (var part in _parts)
        {
            result.Append(part(random));
        }

        return result.ToString();
    }

    private static void FlushLiteral(List<Func<Random, string>> parts, StringBuilder literal)
    {
        if (literal.Length > 0)
        {
            var text = literal.ToString();
            parts.Add(_ => text);
            literal.Clear();
        }
    }

    private static Func<Random, string> Generator(string spec, int position)
    {
        var colon = spec.IndexOf(':');
        var name = colon < 0 ? spec : spec[..colon];
        var argument = colon < 0 ? null : spec[(colon + 1)..];
        switch (name)
        {
            case "word" when argument is null:
                return random => LoremIpsum.Words(1, random.Next());
            case "int":
                var bounds = (argument ?? "").Split('-', 2);
                if (bounds.Length != 2
                    || !int.TryParse(bounds[0], NumberStyles.None, CultureInfo.InvariantCulture, out var low)
                    || !int.TryParse(bounds[1], NumberStyles.None, CultureInfo.InvariantCulture, out var high)
                    || low > high)
                {
                    throw new FormatException($"{{int:...}} at position {position} needs a range such as {{int:1-100}} with the smaller number first.");
                }

                return random => random.NextInt64(low, (long)high + 1).ToString(CultureInfo.InvariantCulture);
            case "pick":
                var choices = (argument ?? "").Split('|');
                if (argument is null || choices.Any(choice => choice.Length == 0))
                {
                    throw new FormatException($"{{pick:...}} at position {position} needs choices separated by '|', such as {{pick:red|green}}.");
                }

                return random => choices[random.Next(choices.Length)];
            case "hex":
            case "alpha":
                if (!int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out var length) || length is < 1 or > MostLength)
                {
                    throw new FormatException($"{{{name}:...}} at position {position} needs a length from 1 to {MostLength}, such as {{{name}:8}}.");
                }

                var alphabet = name == "hex" ? "0123456789abcdef" : "abcdefghijklmnopqrstuvwxyz";
                return random => string.Create(length, random, (span, source) =>
                {
                    for (var index = 0; index < span.Length; index++)
                    {
                        span[index] = alphabet[source.Next(alphabet.Length)];
                    }
                });
            default:
                throw new FormatException($"Unknown generator '{{{spec}}}' at position {position}. Use one of: {string.Join(", ", Generators)}.");
        }
    }
}
