using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary><c>halcyon nim</c>: analyses a game of Nim, giving the nim-sum, who wins and every winning move.</summary>
internal sealed class NimSubcommand : OperandsSubcommand<bool, int>
{
    private const string Misere = "--misere";

    /// <inheritdoc />
    public override string Name => "nim";

    /// <inheritdoc />
    public override string Summary => "Analyse a game of Nim: the nim-sum, who wins, and every winning move.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon nim <heap>... [{Misere}]   (heap sizes; {Misere} means taking the last object loses)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give the size of at least one heap.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Misere];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Misere);
        problem = parsed.Positionals.Count > NimGame.MostHeaps ? $"Give at most {NimGame.MostHeaps} heaps." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand <= NimGame.MostObjects)
        {
            return true;
        }

        problem = $"'{text}' is not a heap size from 0 to {NimGame.MostObjects}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        io.Out.WriteLine($"heaps {string.Join(' ', operands)}{(options ? " (misère: taking the last object loses)" : string.Empty)}");
        io.Out.WriteLine($"nim-sum {NimGame.NimSum(operands)}");
        if (!NimGame.FirstPlayerWins(operands, options))
        {
            io.Out.WriteLine("the player to move loses with perfect play");
            return ExitCode.Success;
        }

        io.Out.WriteLine("the player to move wins with perfect play; winning moves:");
        var moves = NimGame.WinningMoves(operands, options);
        foreach (var move in moves)
        {
            io.Out.WriteLine($"  take {move.Take} from heap {move.Heap} ({operands[move.Heap - 1]} -> {move.Remaining})");
        }

        if (moves.Count == 0)
        {
            io.Out.WriteLine("  none: the game is already over and the opponent took the last object");
        }

        return ExitCode.Success;
    }
}
