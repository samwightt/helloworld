using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon knight</c>: finds a knight's tour, a route that visits every square of a chess board once, and numbers the squares in order.</summary>
internal sealed class KnightSubcommand : OptionsSubcommand<(int Size, int Row, int Column)>
{
    private const string Size = "--size";
    private const string Start = "--start";

    /// <inheritdoc />
    public override string Name => "knight";

    /// <inheritdoc />
    public override string Summary => "Find a knight's tour: number the squares of a chess board in the order a knight visits them.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon knight [{Size} <n>] [{Start} <square>]   (a square is a letter and a number, such as a1)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Start];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Row, int Column) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, KnightsTour.MinimumSize, KnightsTour.MaximumSize, 8, out var size, out problem))
        {
            return false;
        }

        var (row, column) = (size - 1, 0);
        if (parsed.TryGet(Start, out var square) && !TryReadSquare(square, size, out row, out column, out problem))
        {
            return false;
        }

        options = (size, row, column);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Row, int Column) options, SubcommandIo io)
    {
        if (KnightsTour.Find(options.Size, options.Row, options.Column) is not { } tour)
        {
            io.Error.WriteLine($"halcyon knight: no knight's tour starts there on a {options.Size} by {options.Size} board.");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(KnightsTour.Render(tour));
        return ExitCode.Success;
    }

    private static bool TryReadSquare(string text, int size, out int row, out int column, out string? problem)
    {
        (row, column, problem) = (0, 0, null);
        if (text.Length >= 2 && char.IsAsciiLetterLower(text[0]) && int.TryParse(text[1..], out var rank) && text[0] - 'a' < size && rank >= 1 && rank <= size)
        {
            (row, column) = (size - rank, text[0] - 'a');
            return true;
        }

        problem = $"'{text}' is not a square of a {size} by {size} board; write a letter and a number, such as a1 (a to {(char)('a' + size - 1)}, 1 to {size}).";
        return false;
    }
}
