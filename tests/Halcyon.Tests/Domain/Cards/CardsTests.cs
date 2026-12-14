using Halcyon.Domain.Cards;

namespace Halcyon.Tests.Domain.Cards;

public class CardsTests
{
    private static IReadOnlyList<Card> Hand(string text) => text.Split(' ').Select(Card.Parse).ToArray();

    [Fact]
    public void Show_WritesAsciiAndSymbolForms()
    {
        var card = Card.Parse("Td");

        Assert.Equal("Td", card.Show(true));
        Assert.Equal("T♦", card.Show(false));
        Assert.Equal(new Card(14, 0), Card.Parse("aS"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1s")]
    [InlineData("Ax")]
    [InlineData("Asx")]
    public void Parse_RejectsNonCards(string text) => Assert.Throws<FormatException>(() => Card.Parse(text));

    [Fact]
    public void Shuffled_HoldsEveryCardOnceAndIsRepeatable()
    {
        var first = Deck.Shuffled(new Random(5));

        Assert.Equal(52, first.Distinct().Count());
        Assert.Equal(first, Deck.Shuffled(new Random(5)));
        Assert.NotEqual(first, Deck.Shuffled(new Random(6)));
    }

    [Fact]
    public void Deal_GivesDistinctCardsToEveryHand()
    {
        var hands = Deck.Deal(new Random(1), 4, 5);

        Assert.Equal(4, hands.Count);
        Assert.Equal(20, hands.SelectMany(hand => hand).Distinct().Count());
        Assert.All(hands, hand => Assert.Equal(5, hand.Count));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 0)]
    [InlineData(11, 5)]
    public void Deal_RejectsImpossibleDeals(int hands, int size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Deck.Deal(new Random(1), hands, size));

    [Fact]
    public void Shuffled_RejectsMissingRandom() => Assert.Throws<ArgumentNullException>(() => Deck.Shuffled(null!));

    [Theory]
    [InlineData("Ts Js Qs Ks As", "Royal flush")]
    [InlineData("5h 6h 7h 8h 9h", "Straight flush")]
    [InlineData("Ah 2h 3h 4h 5h", "Straight flush")]
    [InlineData("9s 9h 9d 9c 2s", "Four of a kind")]
    [InlineData("9s 9h 9d 2c 2s", "Full house")]
    [InlineData("2s 9s 4s Js Ks", "Flush")]
    [InlineData("5s 6h 7d 8c 9s", "Straight")]
    [InlineData("As 2h 3d 4c 5s", "Straight")]
    [InlineData("9s 9h 9d 3c 2s", "Three of a kind")]
    [InlineData("9s 9h 3d 3c 2s", "Two pair")]
    [InlineData("9s 9h 4d 3c 2s", "One pair")]
    [InlineData("Ks Qh 4d 3c 2s", "High card")]
    [InlineData("Qs Kh Ad 2c 3s", "High card")]
    public void Rank_NamesTheHand(string hand, string expected) => Assert.Equal(expected, PokerHandRanker.Rank(Hand(hand)));

    [Fact]
    public void Rank_RejectsBadHands()
    {
        Assert.Throws<ArgumentNullException>(() => PokerHandRanker.Rank(null!));
        Assert.Throws<ArgumentException>(() => PokerHandRanker.Rank(Hand("As Ks Qs")));
        Assert.Throws<ArgumentException>(() => PokerHandRanker.Rank(Hand("As As Ks Qs Js")));
    }
}
