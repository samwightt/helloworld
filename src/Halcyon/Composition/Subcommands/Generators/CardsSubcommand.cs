using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Cards;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon cards</c>: shuffles a 52-card deck and deals hands from it, optionally naming each five-card hand's poker rank.
/// </summary>
internal sealed class CardsSubcommand : ISubcommand
{
    private const string Hands = "--hands";
    private const string Size = "--size";
    private const string Seed = "--seed";
    private const string Ascii = "--ascii";
    private const string Poker = "--poker";

    /// <inheritdoc />
    public string Name => "cards";

    /// <inheritdoc />
    public string Summary => "Shuffle a deck and deal hands, optionally ranked as poker hands.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon cards [{Hands} <n>] [{Size} <n>] [{Poker}] [{Ascii}] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Hands, Size, Seed], [Ascii, Poker], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        var poker = parsed.Has(Poker);
        if (!parsed.TryGetBoundedNumber(Hands, 1, Deck.Size, 1, out var hands, out problem)
            || !parsed.TryGetBoundedNumber(Size, 1, Deck.Size, 5, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (poker && size != 5)
        {
            return SubcommandCatalog.Refuse(this, io, $"{Poker} ranks five-card hands, so {Size} must be 5.");
        }

        try
        {
            var ascii = parsed.Has(Ascii);
            foreach (var hand in Deck.Deal(new Random(seed), hands, size))
            {
                var cards = string.Join(' ', hand.Select(card => card.Show(ascii)));
                io.Out.WriteLine(poker ? $"{cards}  {PokerHandRanker.Rank(hand)}" : cards);
            }

            return ExitCode.Success;
        }
        catch (ArgumentOutOfRangeException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
