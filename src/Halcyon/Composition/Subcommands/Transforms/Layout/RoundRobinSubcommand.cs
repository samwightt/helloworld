using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Brackets;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon roundrobin</c>: writes a round-robin fixture list (everyone plays everyone) for the entrants listed one per line, optionally
/// with home and away legs and a shuffled order.
/// </summary>
internal sealed class RoundRobinSubcommand : TextInputSubcommand<(bool Double, bool Shuffle, int? Seed)>
{
    private const string Double = "--double";
    private const string Shuffle = "--shuffle";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "roundrobin";

    /// <inheritdoc />
    public override string Summary => "Write a round-robin fixture list: everyone plays everyone.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon roundrobin [<file> | -] [{Double}] [{Shuffle}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Double, Shuffle];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Double, bool Shuffle, int? Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetNumber(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (parsed.Has(Double), parsed.Has(Shuffle) || seed is not null, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Double, bool Shuffle, int? Seed) options, string text, SubcommandIo io)
    {
        var entrants = text.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        if (options.Shuffle)
        {
            var random = options.Seed is { } seed ? new Random(seed) : new Random();
            entrants = entrants.OrderBy(_ => random.Next()).ToList();
        }

        IReadOnlyList<RoundRobin.Round> rounds;
        try
        {
            rounds = RoundRobin.Schedule(entrants, options.Double);
        }
        catch (ArgumentException failure)
        {
            io.Error.WriteLine($"halcyon roundrobin: {failure.Message}");
            return ExitCode.Failure;
        }

        for (var index = 0; index < rounds.Count; index++)
        {
            io.Out.WriteLine($"Round {index + 1}");
            foreach (var (home, away) in rounds[index].Matches)
            {
                io.Out.WriteLine($"  {home} vs {away}");
            }

            if (rounds[index].Rest is { } rest)
            {
                io.Out.WriteLine($"  {rest} (bye)");
            }
        }

        return ExitCode.Success;
    }
}
