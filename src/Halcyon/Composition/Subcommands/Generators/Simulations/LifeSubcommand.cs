using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon life</c>: runs Conway's Game of Life from a pattern file (or standard input) or a random start, and prints the last generation or every one.
/// </summary>
internal sealed class LifeSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Density = "--density";
    private const string Seed = "--seed";
    private const string Generations = "--generations";
    private const string Frames = "--frames";
    private const int MostGenerations = 1000;

    /// <inheritdoc />
    public string Name => "life";

    /// <inheritdoc />
    public string Summary => "Run Conway's Game of Life from a pattern or a random start and print the result.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon life [<pattern-file> | -] [{Width} <n>] [{Height} <n>] [{Density} <percent>] [{Seed} <n>] [{Generations} <n>] [{Frames}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Height, Density, Seed, Generations], [Frames], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Width, Life.LeastSide, Life.MostSide, 30, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Life.LeastSide, Life.MostSide, 15, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Density, 0, 100, 30, out var density, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !parsed.TryGetBoundedNumber(Generations, 0, MostGenerations, 10, out var generations, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        Life life;
        if (parsed.Positionals.Count == 1)
        {
            if (!SubcommandInput.TryRead(Name, io, parsed.Positionals[0], out var text))
            {
                return ExitCode.Failure;
            }

            try
            {
                life = Life.Parse(text);
            }
            catch (FormatException failure)
            {
                return SubcommandCatalog.Refuse(this, io, failure.Message);
            }
        }
        else
        {
            life = Life.Random(width, height, density / 100.0, new Random(seed));
        }

        if (parsed.Has(Frames))
        {
            io.Out.WriteLine(life.Render());
        }

        for (var generation = 0; generation < generations; generation++)
        {
            life = life.Next();
            if (parsed.Has(Frames))
            {
                io.Out.WriteLine();
                io.Out.WriteLine(life.Render());
            }
        }

        if (!parsed.Has(Frames))
        {
            io.Out.WriteLine(life.Render());
        }

        return ExitCode.Success;
    }
}
