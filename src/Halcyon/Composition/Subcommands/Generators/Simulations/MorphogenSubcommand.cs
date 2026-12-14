using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon morphogen</c>: grows Turing-style patterns of spots, coral or worms with the Gray-Scott reaction-diffusion model.</summary>
internal sealed class MorphogenSubcommand : OptionsSubcommand<(int Width, int Height, double Feed, double Kill, int Steps, int Seed)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Pattern = "--pattern";
    private const string Feed = "--feed";
    private const string Kill = "--kill";
    private const string Steps = "--steps";
    private const string Seed = "--seed";

    private static readonly NamedChoices<(double Feed, double Kill)> Patterns = new(
        "pattern",
        ("spots", (0.035, 0.065)),
        ("coral", (0.0545, 0.062)),
        ("mitosis", (0.0367, 0.0649)),
        ("worms", (0.078, 0.061)));

    /// <inheritdoc />
    public override string Name => "morphogen";

    /// <inheritdoc />
    public override string Summary => "Grow Turing-style patterns (spots, coral, worms) with Gray-Scott reaction-diffusion.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon morphogen [{Pattern} {Patterns.Usage}] [{Feed} <0-0.1>] [{Kill} <0-0.1>] [{Width} <n>] [{Height} <n>] [{Steps} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Pattern, Feed, Kill, Width, Height, Steps, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, double Feed, double Kill, int Steps, int Seed) options, out string? problem)
    {
        options = default;
        if (!Patterns.TryResolve(parsed, Pattern, (0.0545, 0.062), out var preset, out problem)
            || !parsed.TryGetBoundedDouble(Feed, 0, 0.1, preset.Feed, out var feed, out problem)
            || !parsed.TryGetBoundedDouble(Kill, 0, 0.1, preset.Kill, out var kill, out problem)
            || !parsed.TryGetBoundedNumber(Width, ReactionDiffusion.LeastSide, ReactionDiffusion.MostSide, 64, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, ReactionDiffusion.LeastSide, ReactionDiffusion.MostSide, 28, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 0, ReactionDiffusion.MostSteps, 4000, out var steps, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (width, height, feed, kill, steps, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, double Feed, double Kill, int Steps, int Seed) options, SubcommandIo io)
    {
        var field = ReactionDiffusion.Seed(options.Width, options.Height, options.Feed, options.Kill, new Random(options.Seed));
        field.Run(options.Steps);
        foreach (var line in field.Render())
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"feed {options.Feed:0.####}, kill {options.Kill:0.####}, {options.Steps} steps: {field.Coverage * 100:0}% of the field is pattern, peak V {field.PeakV:0.###}"));
        return ExitCode.Success;
    }
}
