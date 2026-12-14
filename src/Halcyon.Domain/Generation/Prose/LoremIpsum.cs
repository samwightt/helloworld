using System.Text;

namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// Generates placeholder ("lorem ipsum") text: words, sentences or paragraphs drawn from a fixed vocabulary. The same seed
/// always gives the same text, so output can be reproduced in tests, documents and scripts.
/// </summary>
internal static class LoremIpsum
{
    /// <summary>The most words, sentences or paragraphs one call may ask for, so a typo cannot produce gigabytes.</summary>
    public const int MostUnits = 10_000;

    private static readonly string[] Vocabulary =
    [
        "lorem", "ipsum", "dolor", "sit", "amet", "consectetur", "adipiscing", "elit", "sed", "do", "eiusmod", "tempor",
        "incididunt", "ut", "labore", "et", "dolore", "magna", "aliqua", "enim", "ad", "minim", "veniam", "quis", "nostrud",
        "exercitation", "ullamco", "laboris", "nisi", "aliquip", "ex", "ea", "commodo", "consequat", "duis", "aute", "irure",
        "in", "reprehenderit", "voluptate", "velit", "esse", "cillum", "eu", "fugiat", "nulla", "pariatur", "excepteur",
        "sint", "occaecat", "cupidatat", "non", "proident", "sunt", "culpa", "qui", "officia", "deserunt", "mollit", "anim",
        "id", "est", "laborum",
    ];

    /// <summary>Makes a run of lower-case words separated by single spaces.</summary>
    /// <param name="count">How many words, from 1 to <see cref="MostUnits"/>.</param>
    /// <param name="seed">Chooses the words; the same seed always gives the same words.</param>
    /// <returns>The words, with no punctuation.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is outside 1 to <see cref="MostUnits"/>.</exception>
    public static string Words(int count, int seed)
    {
        Check(count);
        return string.Join(' ', PickWords(new Random(seed), count));
    }

    /// <summary>Makes sentences of 5 to 12 words, each capitalised and ending with a full stop, separated by single spaces.</summary>
    /// <param name="count">How many sentences, from 1 to <see cref="MostUnits"/>.</param>
    /// <param name="seed">Chooses the words and sentence lengths; the same seed always gives the same text.</param>
    /// <returns>The sentences on one line.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is outside 1 to <see cref="MostUnits"/>.</exception>
    public static string Sentences(int count, int seed)
    {
        Check(count);
        return string.Join(' ', SentenceList(new Random(seed), count));
    }

    /// <summary>Makes paragraphs of 3 to 6 sentences, separated by one blank line.</summary>
    /// <param name="count">How many paragraphs, from 1 to <see cref="MostUnits"/>.</param>
    /// <param name="seed">Chooses the words, sentence lengths and paragraph lengths; the same seed always gives the same text.</param>
    /// <returns>The paragraphs, joined by blank lines (<c>\n\n</c>).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is outside 1 to <see cref="MostUnits"/>.</exception>
    public static string Paragraphs(int count, int seed)
    {
        Check(count);
        var random = new Random(seed);
        var paragraphs = new List<string>(count);
        for (var index = 0; index < count; index++)
        {
            paragraphs.Add(string.Join(' ', SentenceList(random, random.Next(3, 7))));
        }

        return string.Join("\n\n", paragraphs);
    }

    private static void Check(int count)
    {
        if (count is < 1 or > MostUnits)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, $"Ask for between 1 and {MostUnits} items.");
        }
    }

    private static IEnumerable<string> PickWords(Random random, int count)
    {
        for (var index = 0; index < count; index++)
        {
            yield return Vocabulary[random.Next(Vocabulary.Length)];
        }
    }

    private static List<string> SentenceList(Random random, int count)
    {
        var sentences = new List<string>(count);
        for (var index = 0; index < count; index++)
        {
            var words = PickWords(random, random.Next(5, 13)).ToArray();
            var text = new StringBuilder(string.Join(' ', words));
            text[0] = char.ToUpperInvariant(text[0]);
            sentences.Add(text.Append('.').ToString());
        }

        return sentences;
    }
}
