using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon minesweeper</c>: lays out a Minesweeper board and shows its opening move, or the whole solution.</summary>
internal sealed class MinesweeperSubcommand : OptionsSubcommand<(int Width, int Height, int Mines, int Seed, bool Reveal)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Mines = "--mines";
    private const string Seed = "--seed";
    private const string Reveal = "--reveal";

    /// <inheritdoc />
    public override string Name => "minesweeper";

    /// <inheritdoc />
    public override string Summary => "Lay out a Minesweeper board: the opening move, or every square revealed.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon minesweeper [{Width} <n>] [{Height} <n>] [{Mines} <n>] [{Seed} <n>] [{Reveal}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Mines, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Reveal];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Mines, int Seed, bool Reveal) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, Minesweeper.LeastSide, Minesweeper.MostSide, 9, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Minesweeper.LeastSide, Minesweeper.MostSide, 9, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Mines, 1, (width * height) - 1, Math.Min(10, (width * height) - 1), out var mines, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, mines, seed, parsed.Has(Reveal));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Mines, int Seed, bool Reveal) options, SubcommandIo io)
    {
        io.Out.WriteLine(Minesweeper.Create(options.Width, options.Height, options.Mines, new Random(options.Seed)).Render(options.Reveal));
        return ExitCode.Success;
    }
}
