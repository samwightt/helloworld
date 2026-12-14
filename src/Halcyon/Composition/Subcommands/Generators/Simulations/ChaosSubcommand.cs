using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon chaos</c>: plays the chaos game and draws the fractal it traces.</summary>
internal sealed class ChaosSubcommand : OptionsSubcommand<(int Sides, int Ratio, int Points, int Width, int Height, int Seed, bool NoRepeat)>
{
    private const string Sides = "--sides";
    private const string Ratio = "--ratio";
    private const string Points = "--points";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Seed = "--seed";
    private const string NoRepeat = "--no-repeat";

    /// <inheritdoc />
    public override string Name => "chaos";

    /// <inheritdoc />
    public override string Summary => "Play the chaos game: a point hopping towards random polygon corners draws a fractal.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon chaos [{Sides} <{ChaosGame.LeastSides}-{ChaosGame.MostSides}>] [{Ratio} <{ChaosGame.LeastRatio}-{ChaosGame.MostRatio}>] [{Points} <n>] [{Width} <n>] [{Height} <n>] [{Seed} <n>] [{NoRepeat}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Sides, Ratio, Points, Width, Height, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [NoRepeat];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Sides, int Ratio, int Points, int Width, int Height, int Seed, bool NoRepeat) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Sides, ChaosGame.LeastSides, ChaosGame.MostSides, 3, out var sides, out problem)
            || !parsed.TryGetBoundedNumber(Ratio, ChaosGame.LeastRatio, ChaosGame.MostRatio, 50, out var ratio, out problem)
            || !parsed.TryGetBoundedNumber(Points, 0, ChaosGame.MostPoints, 30_000, out var points, out problem)
            || !parsed.TryGetBoundedNumber(Width, ChaosGame.LeastSide, ChaosGame.MostSide, 61, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, ChaosGame.LeastSide, ChaosGame.MostSide, 30, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (sides, ratio, points, width, height, seed, parsed.Has(NoRepeat));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Sides, int Ratio, int Points, int Width, int Height, int Seed, bool NoRepeat) options, SubcommandIo io)
    {
        var game = ChaosGame.Play(options.Sides, options.Ratio, options.Points, options.Width, options.Height, options.NoRepeat, new Random(options.Seed));
        foreach (var line in game.Render())
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
