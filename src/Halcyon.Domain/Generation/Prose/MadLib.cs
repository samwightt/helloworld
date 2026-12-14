namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// A story with blanks, <c>{kind}</c> or <c>{kind:label}</c>, filled with random words of that kind (<see cref="WordBank.Kinds"/>).
/// Blanks with the same label get the same word wherever they appear, and a label can be pinned to a word of the user's choosing.
/// </summary>
internal sealed class MadLib
{
    private sealed record State(Random Random, Dictionary<string, string> Remembered);

    private readonly List<Func<State, string>> _parts;
    private readonly HashSet<string> _labels;

    private MadLib(List<Func<State, string>> parts, HashSet<string> labels)
    {
        _parts = parts;
        _labels = labels;
    }

    /// <summary>The labels the story uses, in no particular order.</summary>
    public IReadOnlyCollection<string> Labels => _labels;

    /// <summary>Reads a story.</summary>
    /// <param name="text">The story; <c>{{</c> and <c>}}</c> are literal braces.</param>
    /// <returns>The story.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">A brace is unclosed or stray, a kind is unknown, or a label is empty.</exception>
    public static MadLib Parse(string text)
    {
        var labels = new HashSet<string>(StringComparer.Ordinal);
        var parts = BraceTemplate.Parse<State>(text, (spec, position) =>
        {
            var colon = spec.IndexOf(':');
            var kind = colon < 0 ? spec : spec[..colon];
            var label = colon < 0 ? null : spec[(colon + 1)..];
            if (!WordBank.Kinds.Contains(kind))
            {
                throw new FormatException($"Unknown kind of word '{{{spec}}}' at position {position}. Use one of: {string.Join(", ", WordBank.Kinds)}.");
            }

            if (label is { Length: 0 })
            {
                throw new FormatException($"The blank '{{{spec}}}' at position {position} has an empty label; write {{{kind}:label}} or {{{kind}}}.");
            }

            if (label is null)
            {
                return state => WordBank.Pick(kind, state.Random);
            }

            labels.Add(label);
            return state =>
            {
                if (!state.Remembered.TryGetValue(label, out var word))
                {
                    state.Remembered[label] = word = WordBank.Pick(kind, state.Random);
                }

                return word;
            };
        });

        return new MadLib(parts, labels);
    }

    /// <summary>Fills in the blanks.</summary>
    /// <param name="random">The source of randomness; seed it for repeatable stories.</param>
    /// <param name="pins">Words chosen by the user for labels (label to word); may be <see langword="null"/> for none.</param>
    /// <returns>The story with every blank filled.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A pin names a label the story does not use.</exception>
    public string Fill(Random random, IReadOnlyDictionary<string, string>? pins = null)
    {
        ArgumentNullException.ThrowIfNull(random);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (label, word) in pins ?? new Dictionary<string, string>())
        {
            if (!_labels.Contains(label))
            {
                throw new ArgumentException($"The story has no blank labelled '{label}'.", nameof(pins));
            }

            remembered[label] = word;
        }

        var state = new State(random, remembered);
        return string.Concat(_parts.Select(part => part(state)));
    }
}
