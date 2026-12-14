using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon terrain</c>: draws a seeded map of seas, coasts, forests and mountains made from layered noise.
/// </summary>
internal sealed class TerrainSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";
    private const string Scale = "--scale";
    private const string Sea = "--sea";

    /// <inheritdoc />
    public string Name => "terrain";

    /// <inheritdoc />
    public string Summary => "Draw a random map of sea, coast, forest and mountains from layered noise.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon terrain [{Width} <n>] [{Height} <n>] [{Seed} <n>] [{Scale} <n>] [{Sea} <percent>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Height, Seed, Scale, Sea], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Width, Terrain.LeastSide, Terrain.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Terrain.LeastSide, Terrain.MostSide, 20, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Scale, Terrain.LeastScale, Terrain.MostScale, 12, out var scale, out problem)
            || !parsed.TryGetBoundedNumber(Sea, 0, Terrain.MostSea, 35, out var sea, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        io.Out.WriteLine(Terrain.Create(width, height, scale, sea, seed).Render());
        return ExitCode.Success;
    }
}
