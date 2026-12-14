using Halcyon.Domain.Cards;
using Halcyon.Domain.Generation;
using Halcyon.Domain.Text.Brackets;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that make games and puzzles: the Lua counterparts of <c>cards</c>, <c>sandpile</c>, <c>nonogram</c> and <c>bracket</c>.</summary>
internal static class LuaGameFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("cards", Cards),
        new("sandpile", args => Sandpile.Render(Sandpile.Settle(Count(args, 0), Count(args, 1)), " .*#")),
        new("nonogram", args => Nonogram.Random(Count(args, 0), Count(args, 1), 0.55, new Random(Seed(args, 2))).Render(Flag(args, 3))),
        new("bracket", Bracket),
    ];

    private static int Optional(IReadOnlyList<object?> args, int index, int fallback) =>
        args.Count > index && args[index] is not null ? Count(args, index) : fallback;

    private static object? Cards(IReadOnlyList<object?> args)
    {
        var ascii = Flag(args, 3);
        var hands = Deck.Deal(new Random(Seed(args, 2)), Optional(args, 0, 1), Optional(args, 1, 5));
        return string.Join('\n', hands.Select(hand => string.Join(' ', hand.Select(card => card.Show(ascii)))));
    }

    private static object? Bracket(IReadOnlyList<object?> args)
    {
        var entrants = Text(args, 0).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        if (args.Count > 1 && args[1] is not null)
        {
            var random = new Random(Count(args, 1));
            entrants = entrants.OrderBy(_ => random.Next()).ToList();
        }

        return string.Join('\n', TournamentBracket.Render(entrants));
    }
}
