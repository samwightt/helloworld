using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon dla</c>: grows a diffusion-limited aggregation cluster from random walkers.</summary>
internal sealed class DlaSubcommand : OptionsSubcommand<(int Width, int Height, int Particles, int Stickiness, int Seed, bool Plain)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Particles = "--particles";
    private const string Stickiness = "--stickiness";
    private const string Seed = "--seed";
    private const string Plain = "--plain";

    /// <inheritdoc />
    public override string Name => "dla";

    /// <inheritdoc />
    public override string Summary => "Grow a diffusion-limited aggregation cluster: random walkers sticking into coral-like fractals.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon dla [{Width} <n>] [{Height} <n>] [{Particles} <n>] [{Stickiness} <1-100>] [{Seed} <n>] [{Plain}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Particles, Stickiness, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Plain];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Particles, int Stickiness, int Seed, bool Plain) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, DiffusionAggregation.LeastSide, DiffusionAggregation.MostSide, 61, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, DiffusionAggregation.LeastSide, DiffusionAggregation.MostSide, 31, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Particles, 0, DiffusionAggregation.MostParticles, 400, out var particles, out problem)
            || !parsed.TryGetBoundedNumber(Stickiness, 1, 100, 100, out var stickiness, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, particles, stickiness, seed, parsed.Has(Plain));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Particles, int Stickiness, int Seed, bool Plain) options, SubcommandIo io)
    {
        var cluster = DiffusionAggregation.Grow(options.Width, options.Height, options.Particles, options.Stickiness, new Random(options.Seed));
        foreach (var line in cluster.Render(!options.Plain))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
