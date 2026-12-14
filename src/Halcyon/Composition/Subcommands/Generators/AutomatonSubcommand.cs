using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon automaton</c>: draws the generations of a one-dimensional cellular automaton (a Wolfram rule such as 30, 90 or 110), one row per generation.
/// </summary>
internal sealed class AutomatonSubcommand : ISubcommand
{
    private const string Rule = "--rule";
    private const string Width = "--width";
    private const string Generations = "--generations";
    private const string Start = "--start";
    private const string Seed = "--seed";
    private const string Fill = "--fill";

    private static readonly NamedChoices<bool> Starts = new("start", ("single", false), ("random", true));

    /// <inheritdoc />
    public string Name => "automaton";

    /// <inheritdoc />
    public string Summary => "Draw a 1-D cellular automaton: Wolfram rule 30, 90, 110 and the other 253.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon automaton [{Rule} <0-255>] [{Width} <n>] [{Generations} <n>] [{Start} {Starts.Usage}] [{Seed} <n>] [{Fill} <char>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Rule, Width, Generations, Start, Seed, Fill], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Rule, 0, ElementaryAutomaton.MostRule, 30, out var rule, out problem)
            || !parsed.TryGetBoundedNumber(Width, ElementaryAutomaton.LeastWidth, ElementaryAutomaton.MostWidth, 61, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Generations, 1, ElementaryAutomaton.MostGenerations, 30, out var generations, out problem)
            || !Starts.TryResolve(parsed, Start, false, out var randomStart, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var fill = '#';
        if (parsed.TryGet(Fill, out var fillText))
        {
            if (fillText.Length != 1 || char.IsWhiteSpace(fillText[0]) || char.IsControl(fillText[0]))
            {
                return SubcommandCatalog.Refuse(this, io, $"{Fill} needs one visible character, not '{fillText}'.");
            }

            fill = fillText[0];
        }

        var rows = ElementaryAutomaton.Run(rule, width, generations, randomStart ? new Random(seed) : null);
        io.Out.WriteLine(ElementaryAutomaton.Render(rows, fill, ' '));
        return ExitCode.Success;
    }
}
