namespace Halcyon.Domain.Cards;

/// <summary>A playing card from a standard 52-card deck.</summary>
/// <param name="Rank">The rank, 2 to 14 (11 jack, 12 queen, 13 king, 14 ace).</param>
/// <param name="Suit">The suit, 0 to 3 (spades, hearts, diamonds, clubs).</param>
internal readonly record struct Card(int Rank, int Suit)
{
    private const string RankSymbols = "23456789TJQKA";
    private const string AsciiSuits = "shdc";
    private const string UnicodeSuits = "♠♥♦♣";

    /// <summary>Writes the card as text.</summary>
    /// <param name="ascii"><see langword="true" /> for plain letters (<c>As</c>), <see langword="false" /> for suit symbols (<c>A♠</c>).</param>
    /// <returns>The rank (<c>T</c> for ten) followed by the suit.</returns>
    public string Show(bool ascii) => $"{RankSymbols[Rank - 2]}{(ascii ? AsciiSuits : UnicodeSuits)[Suit]}";

    /// <summary>Reads a card written the way <see cref="Show" /> does in its ASCII form.</summary>
    /// <param name="text">Two characters: a rank (<c>2-9 T J Q K A</c>) and a suit (<c>s h d c</c>), in any case.</param>
    /// <returns>The card.</returns>
    /// <exception cref="FormatException"><paramref name="text" /> is not a card.</exception>
    public static Card Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rank = text.Length == 2 ? RankSymbols.IndexOf(char.ToUpperInvariant(text[0])) : -1;
        var suit = text.Length == 2 ? AsciiSuits.IndexOf(char.ToLowerInvariant(text[1])) : -1;
        return rank < 0 || suit < 0 ? throw new FormatException($"'{text}' is not a card; write a rank and a suit such as As or 7d.") : new Card(rank + 2, suit);
    }
}
