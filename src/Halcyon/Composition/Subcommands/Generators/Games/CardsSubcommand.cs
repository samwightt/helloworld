using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Cards;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary>
/// <c>halcyon cards</c>: shuffles a 52-card deck and deals hands from it, optionally naming each five-card hand's poker rank.
/// </summary>
internal sealed class CardsSubcommand : OptionsSubcommand<(int Hands, int Size, int Seed, bool Ascii, bool Poker)>
{
    private const string Hands = "--hands";
    private const string Size = "--size";
    private const string Seed = "--seed";
    private const string Ascii = "--ascii";
    private const string Poker = "--poker";

    /// <inheritdoc />
    public override string Name => "cards";

    /// <inheritdoc />
    public override string Summary => "Shuffle a deck and deal hands, optionally ranked as poker hands.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon cards [{Hands} <n>] [{Size} <n>] [{Poker}] [{Ascii}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Hands, Size, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Ascii, Poker];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Hands, int Size, int Seed, bool Ascii, bool Poker) options, out string? problem)
    {
        options = default;
        var poker = parsed.Has(Poker);
        if (!parsed.TryGetBoundedNumber(Hands, 1, Deck.Size, 1, out var hands, out problem)
            || !parsed.TryGetBoundedNumber(Size, 1, Deck.Size, 5, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        if (poker && size != 5)
        {
            problem = $"{Poker} ranks five-card hands, so {Size} must be 5.";
            return false;
        }

        options = (hands, size, seed, parsed.Has(Ascii), poker);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Hands, int Size, int Seed, bool Ascii, bool Poker) options, SubcommandIo io)
    {
        try
        {
            foreach (var hand in Deck.Deal(new Random(options.Seed), options.Hands, options.Size))
            {
                var cards = string.Join(' ', hand.Select(card => card.Show(options.Ascii)));
                io.Out.WriteLine(options.Poker ? $"{cards}  {PokerHandRanker.Rank(hand)}" : cards);
            }

            return ExitCode.Success;
        }
        catch (ArgumentOutOfRangeException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
