using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Addressing;
using Halcyon.Domain.Analysis;
using Halcyon.Domain.Generation;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Tables;
using Halcyon.Scripting.Lua;
using Halcyon.Composition.Subcommands.Transforms;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>
/// What a Lua script can call as <c>halcyon.&lt;name&gt;</c>: the application's text generators, offered as plain functions.
/// Each refuses bad arguments with a message naming the function, which the script sees as a Lua error.
/// </summary>
internal static class LuaApi
{
    /// <summary>The functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> Functions { get; } =
    [
        new("lorem_words", args => LoremIpsum.Words(Count(args, 0), Seed(args, 1))),
        new("lorem_sentences", args => LoremIpsum.Sentences(Count(args, 0), Seed(args, 1))),
        new("lorem_paragraphs", args => LoremIpsum.Paragraphs(Count(args, 0), Seed(args, 1))),
        new("markov", args => MarkovChain.Learn(Text(args, 0), args.Count > 3 && args[3] is not null ? Count(args, 3) : 2).Generate(Count(args, 1), Seed(args, 2))),
        new("pattern", args => Pattern.Parse(Text(args, 0)).Generate(new Random(Seed(args, 1)))),
        new("banner", args => BlockLetters.Draw(Text(args, 0), '#', 1, 0)),
        new("cipher", Cipher),
        new("madlib", args => MadLib.Parse(Text(args, 0)).Fill(new Random(Seed(args, 1)))),
        new("words", args => TextStatistics.Of(Text(args, 0)).Words),
        new("sentences", args => TextStatistics.Of(Text(args, 0)).Sentences),
        new("table", args => TextTable.Render(DelimitedText.Parse(Text(args, 0), ','), TableStyle.Plain, true, CellAlignment.Left)),
        new("maze", args => Maze.Create(Count(args, 0), Count(args, 1), new Random(Seed(args, 2))).Render(args.Count > 3 && args[3] is true)),
        new("wordsearch", args => WordSearch.Create(Text(args, 0).Split(' ', StringSplitOptions.RemoveEmptyEntries), Count(args, 1), new Random(Seed(args, 2))).Render(false)),
        new("diff", Diff),
        new("grammar", args => { var grammar = Grammar.Parse(Text(args, 0)); return grammar.Generate(args.Count > 1 && args[1] is not null ? Text(args, 1) : grammar.Rules[0], new Random(Seed(args, 2))); }),
        new("wrap", args => TextWrapper.Wrap(Text(args, 0), Count(args, 1))),
        new("case", Recase),
        new("greeting", Greeting),
    ];

    private static string Text(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is string text ? text : throw new ArgumentException($"argument {index + 1} must be a string.");

    private static int Count(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is double number && number == Math.Floor(number) && Math.Abs(number) < int.MaxValue
            ? (int)number
            : throw new ArgumentException($"argument {index + 1} must be a whole number.");

    private static int Seed(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is not null ? Count(args, index) : 0;

    private static object? Diff(IReadOnlyList<object?> args) =>
        string.Join('\n', LineDiff.Compute(LineSplitter.Split(Text(args, 0)), LineSplitter.Split(Text(args, 1)))
            .Select(line => (line.Kind switch { DiffKind.Removed => "- ", DiffKind.Added => "+ ", _ => "  " }) + line.Text));

    private static object? Cipher(IReadOnlyList<object?> args)
    {
        var parameter = args.Count > 2 ? args[2] : null;
        var cipher = CipherFactory.Create(Text(args, 0), parameter is double ? Count(args, 2) : 3, parameter as string);
        var text = Text(args, 1);
        return args.Count > 3 && args[3] is true ? cipher.Decode(text) : cipher.Encode(text);
    }

    private static object? Recase(IReadOnlyList<object?> args)
    {
        var name = Text(args, 0);
        return GreetingCases.TryFind(name, out var rule)
            ? rule(Text(args, 1))
            : throw new ArgumentException($"unknown case '{name}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.");
    }

    private static object? Greeting(IReadOnlyList<object?> args)
    {
        var language = args.Count > 0 && args[0] is not null ? Text(args, 0) : "english";
        return Languages.TryFind(language, out var word)
            ? word
            : throw new ArgumentException($"unknown language '{language}'.");
    }
}
