using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Subcommands.Transforms;
using Halcyon.Composition.Subcommands.Transforms.Layout;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Composition.Subcommands.Transforms.Editing;
using Halcyon.Domain.Analysis;
using Halcyon.Domain.Generation;
using Halcyon.Domain.Json;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Tables;
using Halcyon.Domain.Text.Rewriting;
using Halcyon.Domain.Text.Scrambling;
using Halcyon.Domain.Text.Typos;
using Halcyon.Domain.Trees;
using Halcyon.Scripting.Lua;
using Halcyon.Domain.Text.Wrapping;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that reshape or measure text a script already has: the Lua counterparts of the transform subcommands.</summary>
internal static class LuaTransformFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("cipher", Cipher),
        new("words", args => TextStatistics.Of(Text(args, 0)).Words),
        new("sentences", args => TextStatistics.Of(Text(args, 0)).Sentences),
        new("table", args => TextTable.Render(DelimitedText.Parse(Text(args, 0), ','), TableStyle.Plain, true, CellAlignment.Left)),
        new("diff", Diff),
        new("tree", args => OutlineTree.FromOutline(Text(args, 0)).Render(Flag(args, 1))),
        new("json", Json),
        new("replace", args => new PatternRewriter(Text(args, 1), false).Replace(Text(args, 0), Text(args, 2))),
        new("wrap", args => TextWrapper.Wrap(Text(args, 0), Count(args, 1))),
        new("scramble", args => Scrambler.Scramble(Text(args, 0), Choice(args, 1, ScrambleMode.Inner), new Random(Seed(args, 2)))),
        new("typo", args => Typist.Spoil(Text(args, 0), args.Count > 1 && args[1] is not null ? Count(args, 1) : 5, new Random(Seed(args, 2)))),
        new("case", Recase),
    ];

    private static object? Json(IReadOnlyList<object?> args)
    {
        try
        {
            return JsonQuery.Write(JsonQuery.Select(JsonQuery.Parse(Text(args, 0)), TextOr(args, 1, "")), false, true);
        }
        catch (Exception failure) when (failure is FormatException or KeyNotFoundException)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Diff(IReadOnlyList<object?> args) =>
        string.Join('\n', LineDiff.Compute(LineSplitter.Split(Text(args, 0)), LineSplitter.Split(Text(args, 1)))
            .Select(line => (line.Kind switch { DiffKind.Removed => "- ", DiffKind.Added => "+ ", _ => "  " }) + line.Text));

    private static object? Cipher(IReadOnlyList<object?> args)
    {
        var parameter = args.Count > 2 ? args[2] : null;
        var cipher = CipherFactory.Create(Text(args, 0), parameter is double ? Count(args, 2) : 3, parameter as string);
        var text = Text(args, 1);
        return Flag(args, 3) ? cipher.Decode(text) : cipher.Encode(text);
    }

    private static object? Recase(IReadOnlyList<object?> args)
    {
        var name = Text(args, 0);
        return GreetingCases.TryFind(name, out var rule)
            ? rule(Text(args, 1))
            : throw new ArgumentException($"unknown case '{name}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.");
    }
}
