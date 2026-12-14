using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon hanoi</c>: solves the Towers of Hanoi, listing the moves or drawing the position after any number of them.</summary>
internal sealed class HanoiSubcommand : OptionsSubcommand<(int Disks, long? Step, bool Moves)>
{
    private const string Disks = "--disks";
    private const string Step = "--step";
    private const string Moves = "--moves";

    /// <inheritdoc />
    public override string Name => "hanoi";

    /// <inheritdoc />
    public override string Summary => "Solve the Towers of Hanoi: list the moves or draw the position after a move.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon hanoi [{Disks} <n>] [{Moves} | {Step} <k>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Disks, Step];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Moves];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Disks, long? Step, bool Moves) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Disks, TowersOfHanoi.MinimumDisks, TowersOfHanoi.MaximumDisks, 3, out var disks, out problem))
        {
            return false;
        }

        long? step = null;
        if (parsed.TryGet(Step, out var stepText))
        {
            if (!parsed.TryGetBoundedNumber(Step, 0, (int)TowersOfHanoi.MoveCount(disks), 0, out var stepNumber, out problem))
            {
                return false;
            }

            step = stepNumber;
        }

        if (parsed.Has(Moves) && step is not null)
        {
            problem = $"{Moves} and {Step} cannot be used together.";
            return false;
        }

        options = (disks, step, parsed.Has(Moves));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Disks, long? Step, bool Moves) options, SubcommandIo io)
    {
        if (options.Moves)
        {
            var moves = TowersOfHanoi.Solve(options.Disks);
            for (var index = 0; index < moves.Count; index++)
            {
                var move = moves[index];
                io.Out.WriteLine($"{index + 1}: disk {move.Disk} {TowersOfHanoi.PegNames[move.From]} -> {TowersOfHanoi.PegNames[move.To]}");
            }

            return ExitCode.Success;
        }

        var steps = options.Step ?? 0;
        io.Out.WriteLine(TowersOfHanoi.Render(TowersOfHanoi.Position(options.Disks, steps), options.Disks));
        return ExitCode.Success;
    }
}
