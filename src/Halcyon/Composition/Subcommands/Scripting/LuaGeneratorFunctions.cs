using System.Globalization;
using Halcyon.Domain.Addressing;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calendars;
using Halcyon.Domain.Dice;
using Halcyon.Domain.Generation.Prose;
using Halcyon.Domain.Generation.Puzzles;
using Halcyon.Domain.Generation.Simulations;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that make text from a seed: the Lua counterparts of the generator subcommands.</summary>
internal static class LuaGeneratorFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("ulam", args => string.Join('\n', UlamSpiral.Render(CountOr(args, 0, 31), args.Count > 1 && args[1] is not null ? Count(args, 1) : 1, '#', '.'))),
        new("voronoi", args => string.Join('\n', VoronoiDiagram.Create(CountOr(args, 0, 40), CountOr(args, 1, 12), CountOr(args, 2, 6), Choice(args, 4, VoronoiMetric.Euclidean), new Random(Seed(args, 3))).Render(Flag(args, 5)))),
        new("dla", args => string.Join('\n', DiffusionAggregation.Grow(CountOr(args, 0, 41), CountOr(args, 1, 21), CountOr(args, 2, 300), CountOr(args, 3, 100), new Random(Seed(args, 4))).Render(!Flag(args, 5)))),
        new("chaos", args => string.Join('\n', ChaosGame.Play(CountOr(args, 0, 3), CountOr(args, 1, 50), CountOr(args, 2, 20_000), CountOr(args, 3, 61), CountOr(args, 4, 30), Flag(args, 6), new Random(Seed(args, 5))).Render())),
        new("turing", args => Turing(args)),
        new("montecarlo", args => Guard(() => MonteCarlo(args))),
        new("lorem_words", args => LoremIpsum.Words(Count(args, 0), Seed(args, 1))),
        new("lorem_sentences", args => LoremIpsum.Sentences(Count(args, 0), Seed(args, 1))),
        new("lorem_paragraphs", args => LoremIpsum.Paragraphs(Count(args, 0), Seed(args, 1))),
        new("markov", args => MarkovChain.Learn(Text(args, 0), args.Count > 3 && args[3] is not null ? Count(args, 3) : 2).Generate(Count(args, 1), Seed(args, 2))),
        new("pattern", args => Pattern.Parse(Text(args, 0)).Generate(new Random(Seed(args, 1)))),
        new("banner", args => BlockLetters.Draw(Text(args, 0), '#', 1, 0)),
        new("madlib", args => MadLib.Parse(Text(args, 0)).Fill(new Random(Seed(args, 1)))),
        new("maze", args => Maze.Create(Count(args, 0), Count(args, 1), new Random(Seed(args, 2))).Render(Flag(args, 3))),
        new("wordsearch", args => WordSearch.Create(Text(args, 0).Split(' ', StringSplitOptions.RemoveEmptyEntries), Count(args, 1), new Random(Seed(args, 2))).Render(false)),
        new("grammar", Grammar),
        new("automaton", args => ElementaryAutomaton.Render(ElementaryAutomaton.Run(Count(args, 0), Count(args, 1), Count(args, 2), args.Count > 3 && args[3] is not null ? new Random(Seed(args, 3)) : null), '#', ' ')),
        new("lsystem", LSystemFunction),
        new("terrain", args => Terrain.Create(Count(args, 0), Count(args, 1), 12, 35, Seed(args, 2)).Render()),
        new("dice", args => DiceExpression.Parse(Text(args, 0)).Roll(new Random(Seed(args, 1))).Total),
        new("calendar", args => MonthCalendar.Render(Count(args, 0), Count(args, 1), DayOfWeek.Monday)),
        new("greeting", Greeting),
    ];

    private static object? Turing(IReadOnlyList<object?> args)
    {
        var run = TuringMachine.Parse(Text(args, 0)).Run(TextOr(args, 1, string.Empty), CountOr(args, 2, 100_000));
        return run.Outcome == TuringMachine.Outcome.Halted
            ? run.Tape
            : throw new ArgumentException($"the machine did not halt ({(run.Outcome == TuringMachine.Outcome.Stuck ? $"stuck in state '{run.State}'" : "step limit reached")} after {run.Steps} steps).");
    }

    private static object? LSystemFunction(IReadOnlyList<object?> args)
    {
        var rules = new Dictionary<string, string>();
        foreach (var rule in TextOr(args, 1, string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = rule.Split('=', 2);
            rules[parts[0]] = parts.Length == 2 ? parts[1] : string.Empty;
        }

        try
        {
            return LSystem.Create(Text(args, 0), rules).Expand(args.Count > 2 && args[2] is not null ? Count(args, 2) : 4);
        }
        catch (InvalidOperationException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Grammar(IReadOnlyList<object?> args)
    {
        var grammar = Domain.Generation.Prose.Grammar.Parse(Text(args, 0));
        return grammar.Generate(TextOr(args, 1, grammar.Rules[0]), new Random(Seed(args, 2)));
    }

    private static object? Greeting(IReadOnlyList<object?> args)
    {
        var language = TextOr(args, 0, "english");
        return Languages.TryFind(language, out var word)
            ? word
            : throw new ArgumentException($"unknown language '{language}'.");
    }

    private static string MonteCarlo(IReadOnlyList<object?> args)
    {
        var experiment = MonteCarloExperiment.Create(Text(args, 0), args.Count > 3 && args[3] is not null ? Count(args, 3) : null);
        var estimate = experiment.Run(CountOr(args, 1, 10_000), new Random(Seed(args, 2)))[^1].Estimate;
        return $"{estimate.ToString("0.#####", CultureInfo.InvariantCulture)} {experiment.Exact.ToString("0.#####", CultureInfo.InvariantCulture)}";
    }
}
