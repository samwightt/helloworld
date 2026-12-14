using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon automaton</c>: draws the generations of a one-dimensional cellular automaton (a Wolfram rule such as 30, 90 or 110), one row per generation.
/// </summary>
internal sealed class AutomatonSubcommand : OptionsSubcommand<(int Rule, int Width, int Generations, bool RandomStart, int Seed, char Fill)>
{
    private const string Rule = "--rule";
    private const string Width = "--width";
    private const string Generations = "--generations";
    private const string Start = "--start";
    private const string Seed = "--seed";
    private const string Fill = "--fill";

    private static readonly NamedChoices<bool> Starts = new("start", ("single", false), ("random", true));

    /// <inheritdoc />
    public override string Name => "automaton";

    /// <inheritdoc />
    public override string Summary => "Draw a 1-D cellular automaton: Wolfram rule 30, 90, 110 and the other 253.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon automaton [{Rule} <0-255>] [{Width} <n>] [{Generations} <n>] [{Start} {Starts.Usage}] [{Seed} <n>] [{Fill} <char>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rule, Width, Generations, Start, Seed, Fill];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Rule, int Width, int Generations, bool RandomStart, int Seed, char Fill) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Rule, 0, ElementaryAutomaton.MostRule, 30, out var rule, out problem)
            || !parsed.TryGetBoundedNumber(Width, ElementaryAutomaton.LeastWidth, ElementaryAutomaton.MostWidth, 61, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Generations, 1, ElementaryAutomaton.MostGenerations, 30, out var generations, out problem)
            || !Starts.TryResolve(parsed, Start, false, out var randomStart, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        var fill = '#';
        if (parsed.TryGet(Fill, out var fillText))
        {
            if (fillText.Length != 1 || char.IsWhiteSpace(fillText[0]) || char.IsControl(fillText[0]))
            {
                problem = $"{Fill} needs one visible character, not '{fillText}'.";
                return false;
            }

            fill = fillText[0];
        }

        options = (rule, width, generations, randomStart, seed, fill);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Rule, int Width, int Generations, bool RandomStart, int Seed, char Fill) options, SubcommandIo io)
    {
        var rows = ElementaryAutomaton.Run(options.Rule, options.Width, options.Generations, options.RandomStart ? new Random(options.Seed) : null);
        io.Out.WriteLine(ElementaryAutomaton.Render(rows, options.Fill, ' '));
        return ExitCode.Success;
    }
}
