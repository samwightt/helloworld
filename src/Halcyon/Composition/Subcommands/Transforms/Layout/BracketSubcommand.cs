using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Brackets;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon bracket</c>: draws a single-elimination tournament bracket for the entrants listed one per line in a file or standard input,
/// in seed order or shuffled with a <c>--seed</c>.
/// </summary>
internal sealed class BracketSubcommand : TextInputSubcommand<(bool Shuffle, int? Seed)>
{
    private const string Shuffle = "--shuffle";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "bracket";

    /// <inheritdoc />
    public override string Summary => "Draw a tournament bracket for a list of entrants (one per line).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bracket [<file> | -] [{Shuffle}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Shuffle];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Shuffle, int? Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetNumber(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (parsed.Has(Shuffle) || seed is not null, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Shuffle, int? Seed) options, string text, SubcommandIo io)
    {
        var entrants = text.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        if (entrants.Count is < TournamentBracket.MinimumEntrants or > TournamentBracket.MaximumEntrants)
        {
            io.Error.WriteLine($"halcyon bracket: give {TournamentBracket.MinimumEntrants} to {TournamentBracket.MaximumEntrants} entrants, one per line (there were {entrants.Count}).");
            return ExitCode.Failure;
        }

        if (options.Shuffle)
        {
            var random = options.Seed is { } seed ? new Random(seed) : new Random();
            entrants = entrants.OrderBy(_ => random.Next()).ToList();
        }

        foreach (var row in TournamentBracket.Render(entrants))
        {
            io.Out.WriteLine(row);
        }

        return ExitCode.Success;
    }
}
