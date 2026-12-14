using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary>
/// <c>halcyon maze</c>: draws a seeded text maze, optionally with its solution marked.
/// </summary>
internal sealed class MazeSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";
    private const string Solve = "--solve";
    private const int DefaultWidth = 12;
    private const int DefaultHeight = 8;

    /// <inheritdoc />
    public string Name => "maze";

    /// <inheritdoc />
    public string Summary => "Draw a random text maze (and optionally its solution).";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon maze [{Width} <cells>] [{Height} <cells>] [{Seed} <n>] [{Solve}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Height, Seed], [Solve], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Width, Maze.LeastSide, Maze.MostSide, DefaultWidth, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Maze.LeastSide, Maze.MostSide, DefaultHeight, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        io.Out.WriteLine(Maze.Create(width, height, new Random(seed)).Render(parsed.Has(Solve)));
        return ExitCode.Success;
    }
}
