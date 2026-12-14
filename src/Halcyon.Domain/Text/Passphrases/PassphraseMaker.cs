using System.Globalization;
using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Domain.Text.Passphrases;

/// <summary>
/// Makes passphrases (several random words joined together) from the words of a text, and says how strong they are.
/// The source of randomness is passed in, so the command can use a cryptographically secure one and the tests a fixed one.
/// </summary>
internal sealed class PassphraseMaker
{
    private readonly IReadOnlyList<string> _vocabulary;

    private PassphraseMaker(IReadOnlyList<string> vocabulary) => _vocabulary = vocabulary;

    /// <summary>The number of different words a passphrase is drawn from.</summary>
    public int VocabularySize => _vocabulary.Count;

    /// <summary>Collects a vocabulary.</summary>
    /// <param name="text">The text whose words are the vocabulary; only words made of letters are used, in lower case, each once.</param>
    /// <param name="minLength">The fewest letters a word may have; at least 1.</param>
    /// <param name="maxLength">The most letters a word may have; at least <paramref name="minLength" />.</param>
    /// <returns>The maker.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The lengths are not a valid range.</exception>
    /// <exception cref="InvalidOperationException">Fewer than two different words qualify, which would make every passphrase the same.</exception>
    public static PassphraseMaker From(string text, int minLength, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(minLength, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, minLength);
        var vocabulary = WordTokenizer.Words(text)
            .Where(word => word.All(char.IsLetter) && word.Length >= minLength && word.Length <= maxLength)
            .Select(word => word.ToLowerInvariant())
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        return vocabulary.Count >= 2
            ? new PassphraseMaker(vocabulary)
            : throw new InvalidOperationException($"Only {vocabulary.Count} usable word(s) of {minLength} to {maxLength} letters; a passphrase needs at least 2 different words.");
    }

    /// <summary>Makes one passphrase.</summary>
    /// <param name="words">How many words, at least 1.</param>
    /// <param name="separator">What goes between the words.</param>
    /// <param name="capitalize">Start each word with a capital letter.</param>
    /// <param name="digit">End with a random digit.</param>
    /// <param name="pick">Chooses a whole number from 0 up to but not including its argument, uniformly.</param>
    /// <returns>The passphrase.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="words" /> is less than 1.</exception>
    public string Make(int words, string separator, bool capitalize, bool digit, Func<int, int> pick)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(words, 1);
        ArgumentNullException.ThrowIfNull(separator);
        ArgumentNullException.ThrowIfNull(pick);
        var chosen = Enumerable.Range(0, words).Select(_ => _vocabulary[pick(_vocabulary.Count)]);
        var phrase = string.Join(separator, capitalize ? chosen.Select(word => char.ToUpperInvariant(word[0]) + word[1..]) : chosen);
        return digit ? phrase + pick(10).ToString(CultureInfo.InvariantCulture) : phrase;
    }

    /// <summary>Measures a passphrase's strength.</summary>
    /// <param name="words">How many words it has.</param>
    /// <param name="digit">Whether it ends in a random digit.</param>
    /// <returns>The bits of entropy: log2 of the number of equally likely passphrases (an attacker who knows the vocabulary must try them all).</returns>
    public double Entropy(int words, bool digit) => words * Math.Log2(_vocabulary.Count) + (digit ? Math.Log2(10) : 0);
}
