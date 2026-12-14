using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary><c>halcyon bingo</c>: prints seeded bingo cards and, on request, a shuffled order of calls.</summary>
internal sealed class BingoSubcommand : OptionsSubcommand<(int Cards, int Seed, int Calls)>
{
    private const string Cards = "--cards";
    private const string Seed = "--seed";
    private const string Calls = "--calls";

    /// <inheritdoc />
    public override string Name => "bingo";

    /// <inheritdoc />
    public override string Summary => "Print bingo cards, and optionally a shuffled list of calls.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bingo [{Cards} <n>] [{Seed} <n>] [{Calls} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Cards, Seed, Calls];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Cards, int Seed, int Calls) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Cards, 1, Bingo.MostCards, 1, out var cards, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !parsed.TryGetBoundedNumber(Calls, 0, 75, 0, out var calls, out problem))
        {
            return false;
        }

        options = (cards, seed, calls);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Cards, int Seed, int Calls) options, SubcommandIo io)
    {
        var random = new Random(options.Seed);
        for (var card = 0; card < options.Cards; card++)
        {
            if (card > 0)
            {
                io.Out.WriteLine();
            }

            io.Out.WriteLine(Bingo.Render(Bingo.Card(random)));
        }

        if (options.Calls > 0)
        {
            io.Out.WriteLine();
            io.Out.WriteLine(string.Join(' ', Bingo.Calls(random).Take(options.Calls)));
        }

        return ExitCode.Success;
    }
}
