using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon terrain</c>: draws a seeded map of seas, coasts, forests and mountains made from layered noise.
/// </summary>
internal sealed class TerrainSubcommand : OptionsSubcommand<(int Width, int Height, int Seed, int Scale, int Sea)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";
    private const string Scale = "--scale";
    private const string Sea = "--sea";

    /// <inheritdoc />
    public override string Name => "terrain";

    /// <inheritdoc />
    public override string Summary => "Draw a random map of sea, coast, forest and mountains from layered noise.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon terrain [{Width} <n>] [{Height} <n>] [{Seed} <n>] [{Scale} <n>] [{Sea} <percent>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Seed, Scale, Sea];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Seed, int Scale, int Sea) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, Terrain.LeastSide, Terrain.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, Terrain.LeastSide, Terrain.MostSide, 20, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Scale, Terrain.LeastScale, Terrain.MostScale, 12, out var scale, out problem)
            || !parsed.TryGetBoundedNumber(Sea, 0, Terrain.MostSea, 35, out var sea, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, seed, scale, sea);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Seed, int Scale, int Sea) options, SubcommandIo io)
    {
        io.Out.WriteLine(Terrain.Create(options.Width, options.Height, options.Scale, options.Sea, options.Seed).Render());
        return ExitCode.Success;
    }
}
