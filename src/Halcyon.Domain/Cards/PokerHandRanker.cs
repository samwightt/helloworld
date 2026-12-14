namespace Halcyon.Domain.Cards;

/// <summary>Names the poker rank of a five-card hand.</summary>
internal static class PokerHandRanker
{
    /// <summary>Names the best category a hand falls into.</summary>
    /// <param name="hand">Exactly five distinct cards.</param>
    /// <returns>For example <c>Royal flush</c>, <c>Full house</c>, <c>Two pair</c> or <c>High card</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="hand" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">The hand does not hold five distinct cards.</exception>
    public static string Rank(IReadOnlyList<Card> hand)
    {
        ArgumentNullException.ThrowIfNull(hand);
        if (hand.Count != 5 || hand.Distinct().Count() != 5)
        {
            throw new ArgumentException("A poker hand is five distinct cards.", nameof(hand));
        }

        var ranks = hand.Select(card => card.Rank).Distinct().Order().ToArray();
        var flush = hand.Select(card => card.Suit).Distinct().Count() == 1;
        var wheel = ranks.SequenceEqual([2, 3, 4, 5, 14]);
        var straight = ranks.Length == 5 && (ranks[4] - ranks[0] == 4 || wheel);
        var groups = hand.GroupBy(card => card.Rank).Select(group => group.Count()).OrderDescending().ToArray();

        return (straight, flush, groups) switch
        {
            (true, true, _) when ranks[0] == 10 => "Royal flush",
            (true, true, _) => "Straight flush",
            (_, _, [4, ..]) => "Four of a kind",
            (_, _, [3, 2]) => "Full house",
            (_, true, _) => "Flush",
            (true, _, _) => "Straight",
            (_, _, [3, ..]) => "Three of a kind",
            (_, _, [2, 2, ..]) => "Two pair",
            (_, _, [2, ..]) => "One pair",
            _ => "High card",
        };
    }
}
