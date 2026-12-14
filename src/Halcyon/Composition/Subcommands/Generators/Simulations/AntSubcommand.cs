using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon ant</c>: walks Langton's ant, or any turmite rule such as <c>LLRR</c>, across a wrapped grid and draws the trail it leaves.</summary>
internal sealed class AntSubcommand : OptionsSubcommand<(string Rule, int Width, int Height, int Steps, string Glyphs)>
{
    private const string Rule = "--rule";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Steps = "--steps";
    private const string Glyphs = "--glyphs";
    private const string DefaultGlyphs = " .:+*#%=oxO&";

    /// <inheritdoc />
    public override string Name => "ant";

    /// <inheritdoc />
    public override string Summary => "Walk Langton's ant (rule RL, or any such as LLRR) and draw the trail it leaves.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ant [{Rule} <letters of L R U N>] [{Width} <n>] [{Height} <n>] [{Steps} <n>] [{Glyphs} <one per colour>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rule, Width, Height, Steps, Glyphs];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Rule, int Width, int Height, int Steps, string Glyphs) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Width, LangtonAnt.LeastSide, LangtonAnt.MostSide, 70, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, LangtonAnt.LeastSide, LangtonAnt.MostSide, 30, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 0, LangtonAnt.MostSteps, 11000, out var steps, out problem))
        {
            return false;
        }

        options = (parsed.TryGet(Rule, out var rule) ? rule : "RL", width, height, steps, parsed.TryGet(Glyphs, out var glyphs) ? glyphs : DefaultGlyphs);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Rule, int Width, int Height, int Steps, string Glyphs) options, SubcommandIo io)
    {
        try
        {
            var ant = LangtonAnt.Create(options.Rule, options.Width, options.Height);
            ant.Run(options.Steps);
            foreach (var line in ant.Render(options.Glyphs))
            {
                io.Out.WriteLine(line);
            }

            var colours = string.Join(", ", ant.ColourCounts().Select((count, colour) => $"{colour}: {count}"));
            io.Out.WriteLine($"rule {options.Rule.ToUpperInvariant()}, {ant.Steps} steps; cells by colour {colours}");
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
