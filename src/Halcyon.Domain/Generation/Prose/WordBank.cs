namespace Halcyon.Domain.Generation.Prose;

/// <summary>Small built-in lists of words by kind, for filling templates.</summary>
internal static class WordBank
{
    private static readonly Dictionary<string, string[]> Words = new(StringComparer.Ordinal)
    {
        ["noun"] = ["lantern", "bicycle", "teapot", "mountain", "violin", "umbrella", "robot", "library", "bridge", "sandwich", "compass", "garden"],
        ["verb"] = ["juggle", "whisper", "dance", "borrow", "paint", "wander", "gather", "polish", "chase", "imagine", "tumble", "launch"],
        ["adjective"] = ["curious", "sleepy", "enormous", "fragile", "cheerful", "mysterious", "ancient", "shiny", "stubborn", "gentle", "wobbly", "brave"],
        ["adverb"] = ["quickly", "softly", "bravely", "eagerly", "clumsily", "gracefully", "secretly", "loudly", "patiently", "carefully", "boldly", "sadly"],
        ["animal"] = ["otter", "heron", "badger", "lynx", "walrus", "gecko", "falcon", "tortoise", "marmot", "pelican", "yak", "newt"],
        ["color"] = ["crimson", "teal", "amber", "violet", "ivory", "indigo", "scarlet", "olive", "turquoise", "maroon", "lavender", "silver"],
        ["place"] = ["harbour", "orchard", "desert", "castle", "lighthouse", "market", "canyon", "meadow", "station", "island", "workshop", "glacier"],
        ["name"] = ["Ada", "Grace", "Linus", "Alan", "Margaret", "Dennis", "Katherine", "Edsger", "Barbara", "Ken", "Radia", "Donald"],
    };

    /// <summary>The kinds of word, in the order they are documented.</summary>
    public static IReadOnlyList<string> Kinds { get; } = Words.Keys.ToArray();

    /// <summary>Picks a word of a kind.</summary>
    /// <param name="kind">One of <see cref="Kinds"/>.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>A word of that kind.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="kind"/> is not one of <see cref="Kinds"/>.</exception>
    public static string Pick(string kind, Random random)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(random);
        return Words.TryGetValue(kind, out var words)
            ? words[random.Next(words.Length)]
            : throw new ArgumentException($"Unknown kind of word '{kind}'. Use one of: {string.Join(", ", Kinds)}.", nameof(kind));
    }
}
