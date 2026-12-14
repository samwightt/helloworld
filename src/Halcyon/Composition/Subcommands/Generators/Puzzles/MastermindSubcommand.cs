using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon mastermind</c>: makes a secret code, scores guesses against it, or plays the whole game with Knuth's strategy.</summary>
internal sealed class MastermindSubcommand : OptionsSubcommand<(int Colors, int Length, string? Secret, int Seed, IReadOnlyList<string> Guesses, bool Solve)>
{
    private const string Colors = "--colors";
    private const string Length = "--length";
    private const string Secret = "--secret";
    private const string Seed = "--seed";
    private const string Guess = "--guess";
    private const string Solve = "--solve";

    /// <inheritdoc />
    public override string Name => "mastermind";

    /// <inheritdoc />
    public override string Summary => "Make a Mastermind secret, score guesses against it, or solve it with Knuth's strategy.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon mastermind [{Colors} <{Mastermind.LeastColors}-{Mastermind.MostColors}>] [{Length} <{Mastermind.LeastLength}-{Mastermind.MostLength}>] [{Secret} <code> | {Seed} <n>] [{Guess} <code>]... [{Solve}]   (codes are letters from A, such as ABCD)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Colors, Length, Secret, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solve];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Guess];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Colors, int Length, string? Secret, int Seed, IReadOnlyList<string> Guesses, bool Solve) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Colors, Mastermind.LeastColors, Mastermind.MostColors, 6, out var colors, out problem)
            || !parsed.TryGetBoundedNumber(Length, Mastermind.LeastLength, Mastermind.MostLength, 4, out var length, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        parsed.TryGet(Secret, out var secret);
        if (secret is not null && parsed.TryGet(Seed, out _))
        {
            problem = $"{Secret} cannot be combined with {Seed}.";
            return false;
        }

        if (secret is not null && Mastermind.Normalize(secret, colors, length) is null)
        {
            problem = $"{Secret} must be {length} letters from A to {(char)('A' + colors - 1)}.";
            return false;
        }

        options = (colors, length, secret, seed, parsed.GetAll(Guess), parsed.Has(Solve));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Colors, int Length, string? Secret, int Seed, IReadOnlyList<string> Guesses, bool Solve) options, SubcommandIo io)
    {
        var secret = options.Secret is null
            ? Mastermind.Random(options.Colors, options.Length, new Random(options.Seed))
            : Mastermind.Normalize(options.Secret, options.Colors, options.Length)!;

        foreach (var guess in options.Guesses)
        {
            if (Mastermind.Normalize(guess, options.Colors, options.Length) is not { } code)
            {
                return SubcommandCatalog.Refuse(this, io, $"{Guess} '{guess}' must be {options.Length} letters from A to {(char)('A' + options.Colors - 1)}.");
            }

            var (exact, misplaced) = Mastermind.Score(secret, code);
            io.Out.WriteLine($"{code}  {exact} exact, {misplaced} misplaced");
        }

        if (options.Solve)
        {
            var turns = Mastermind.Solve(secret, options.Colors, options.Length);
            foreach (var (turn, number) in turns.Select((turn, index) => (turn, index + 1)))
            {
                io.Out.WriteLine($"{number}: {turn.Guess}  {turn.Exact} exact, {turn.Misplaced} misplaced");
            }

            io.Out.WriteLine($"solved in {turns.Count} {(turns.Count == 1 ? "guess" : "guesses")}");
        }
        else if (options.Guesses.Count == 0)
        {
            io.Out.WriteLine(secret);
        }

        return ExitCode.Success;
    }
}
