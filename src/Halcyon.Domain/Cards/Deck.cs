namespace Halcyon.Domain.Cards;

/// <summary>A standard 52-card deck.</summary>
internal static class Deck
{
    /// <summary>The number of cards in the deck.</summary>
    public const int Size = 52;

    /// <summary>Makes a shuffled deck.</summary>
    /// <param name="random">The source of randomness (a Fisher-Yates shuffle).</param>
    /// <returns>All 52 cards, once each, in random order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<Card> Shuffled(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var cards = Enumerable.Range(0, Size).Select(index => new Card(index % 13 + 2, index / 13)).ToArray();
        random.Shuffle(cards);
        return cards;
    }

    /// <summary>Deals hands from the top of a shuffled deck.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <param name="hands">How many hands, at least 1.</param>
    /// <param name="size">The cards in each hand, at least 1.</param>
    /// <returns>The hands; cards go out one hand at a time.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A count is below 1, or more cards are asked for than the deck holds.</exception>
    public static IReadOnlyList<IReadOnlyList<Card>> Deal(Random random, int hands, int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hands, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        if (hands * size > Size)
        {
            throw new ArgumentOutOfRangeException(nameof(hands), hands, $"{hands} hands of {size} need {hands * size} cards, but a deck has {Size}.");
        }

        var deck = Shuffled(random);
        return Enumerable.Range(0, hands).Select(hand => (IReadOnlyList<Card>)deck.Skip(hand * size).Take(size).ToArray()).ToArray();
    }
}
