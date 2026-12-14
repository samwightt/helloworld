namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// A word-level Markov chain learned from sample text: it records which words follow each run of <c>order</c> words, then writes new
/// text by walking those links at random. The same seed always gives the same text.
/// </summary>
internal sealed class MarkovChain
{
    /// <summary>The longest run of words used as context.</summary>
    public const int MostOrder = 5;

    /// <summary>The most words one call may generate.</summary>
    public const int MostWords = 100_000;

    private readonly int _order;
    private readonly Dictionary<string, List<string>> _followers = new(StringComparer.Ordinal);
    private readonly List<string[]> _starts = [];

    private MarkovChain(int order) => _order = order;

    /// <summary>How many different contexts were learned.</summary>
    public int ContextCount => _followers.Count;

    /// <summary>Learns from sample text.</summary>
    /// <param name="corpus">The sample text; words are runs of non-space characters.</param>
    /// <param name="order">How many words of context decide the next one, from 1 to <see cref="MostOrder"/>; higher stays closer to the sample.</param>
    /// <returns>The chain.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="corpus"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="order"/> is outside the range.</exception>
    /// <exception cref="ArgumentException">The sample has no more than <paramref name="order"/> words, so there is nothing to follow.</exception>
    public static MarkovChain Learn(string corpus, int order)
    {
        ArgumentNullException.ThrowIfNull(corpus);
        if (order is < 1 or > MostOrder)
        {
            throw new ArgumentOutOfRangeException(nameof(order), order, $"Use an order between 1 and {MostOrder}.");
        }

        var words = corpus.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length <= order)
        {
            throw new ArgumentException($"The sample needs more than {order} words to learn from.", nameof(corpus));
        }

        var chain = new MarkovChain(order);
        for (var index = 0; index + order < words.Length; index++)
        {
            var context = words[index..(index + order)];
            var key = string.Join(' ', context);
            if (!chain._followers.TryGetValue(key, out var next))
            {
                chain._followers[key] = next = [];
            }

            next.Add(words[index + order]);
            if (index == 0 || char.IsUpper(context[0][0]))
            {
                chain._starts.Add(context);
            }
        }

        return chain;
    }

    /// <summary>Writes text by walking the learned links.</summary>
    /// <param name="count">How many words to write, from 1 to <see cref="MostWords"/>.</param>
    /// <param name="seed">Chooses the path; the same seed always gives the same text.</param>
    /// <returns>The words separated by single spaces. When the walk reaches a context with no follower it restarts at a random sentence start.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is outside the range.</exception>
    public string Generate(int count, int seed)
    {
        if (count is < 1 or > MostWords)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, $"Ask for between 1 and {MostWords} words.");
        }

        return Walk(count, new Random(seed), null);
    }

    /// <summary>Writes text whose first word starts with a given letter.</summary>
    /// <param name="initial">The letter the first word must start with, in either case.</param>
    /// <param name="count">How many words to write, from 1 to <see cref="MostWords"/>.</param>
    /// <param name="random">Chooses the path.</param>
    /// <returns>The words separated by single spaces.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is outside the range.</exception>
    /// <exception cref="ArgumentException">No word of the sample that has a follower starts with <paramref name="initial"/>.</exception>
    public string GenerateStartingWith(char initial, int count, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if (count is < 1 or > MostWords)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, $"Ask for between 1 and {MostWords} words.");
        }

        var matching = _followers.Keys
            .Where(key => char.ToLowerInvariant(FirstLetter(key)) == char.ToLowerInvariant(initial))
            .Select(key => key.Split(' '))
            .ToList();
        if (matching.Count == 0)
        {
            throw new ArgumentException($"No word in the sample starts with '{initial}'.", nameof(initial));
        }

        return Walk(count, random, matching[random.Next(matching.Count)]);
    }

    private static char FirstLetter(string text) => text.FirstOrDefault(char.IsLetterOrDigit);

    private string Walk(int count, Random random, string[]? first)
    {
        var output = new List<string>(count);
        var window = new Queue<string>();
        if (first is not null)
        {
            window = new Queue<string>(first);
            output.AddRange(window.Take(count));
        }

        while (output.Count < count)
        {
            if (window.Count < _order)
            {
                window = new Queue<string>(_starts[random.Next(_starts.Count)]);
                output.AddRange(window.Take(count - output.Count));
                continue;
            }

            var key = string.Join(' ', window);
            if (!_followers.TryGetValue(key, out var next))
            {
                window.Clear();
                continue;
            }

            var word = next[random.Next(next.Count)];
            output.Add(word);
            window.Dequeue();
            window.Enqueue(word);
        }

        return string.Join(' ', output);
    }
}
