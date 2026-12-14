using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary>
/// <c>halcyon maze</c>: draws a seeded text maze, optionally with its solution marked.
/// </summary>
internal sealed class MazeSubcommand : OptionsSubcommand<(int Width, int Height, int Seed, bool Solve)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";
    private const string Solve = "--solve";
    private const int DefaultWidth = 12;
    private const int DefaultHeight = 8;

    /// <inheritdoc />
    public override string Name => "maze";

    /// <inheritdoc />
    public override string Summary => "Draw a random text maze (and optionally its solution).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon maze [{Width} <cells>] [{Height} <cells>] [{Seed} <n>] [{Solve}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Solve];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Seed, bool Solve) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, Maze.LeastSide, Maze.MostSide, DefaultWidth, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Maze.LeastSide, Maze.MostSide, DefaultHeight, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, seed, parsed.Has(Solve));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Seed, bool Solve) options, SubcommandIo io)
    {
        io.Out.WriteLine(Maze.Create(options.Width, options.Height, new Random(options.Seed)).Render(options.Solve));
        return ExitCode.Success;
    }
}
