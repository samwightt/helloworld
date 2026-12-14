using Halcyon.Domain.Analysis;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Anagrams;
using Halcyon.Domain.Text.Hashing;
using Halcyon.Domain.Text.Inspection;
using Halcyon.Domain.Text.Rewriting;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that search or measure a text a script already has: the Lua counterparts of <c>grep</c>, <c>hash</c>, <c>freq</c>, <c>inspect</c>, <c>anagram</c> and <c>calc</c>.</summary>
internal static class LuaAnalysisFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("grep", Grep),
        new("crc", args => Guard(() => CrcModel.Named(TextOr(args, 1, "crc32")) is var model ? model.Format(model.Compute(System.Text.Encoding.UTF8.GetBytes(Text(args, 0))), Flag(args, 2)) : null)),
        new("hash", args => TextHasher.Hash(Text(args, 0), Choice(args, 1, HashKind.Sha256))),
        new("freq", Freq),
        new("inspect", args => string.Join('\n', CharacterInspector.Render(CharacterInspector.Describe(Text(args, 0))))),
        new("anagram", Anagram),
        new("calc", Calc),
    ];

    private static object? Grep(IReadOnlyList<object?> args)
    {
        var matcher = new PatternRewriter(Text(args, 1), false);
        var context = args.Count > 3 && args[3] is not null ? Count(args, 3) : 0;
        try
        {
            var found = LineSearch.Find(LineSplitter.Split(Text(args, 0)), matcher.IsMatch, Flag(args, 2), context);
            return string.Join('\n', LineSearch.Format(found, false, context > 0));
        }
        catch (InvalidOperationException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Freq(IReadOnlyList<object?> args)
    {
        var top = args.Count > 2 && args[2] is not null ? Count(args, 2) : 10;
        return string.Join('\n', FrequencyCounter.Count(Text(args, 0), Choice(args, 1, FrequencyUnit.Words), Flag(args, 3)).Take(Math.Max(0, top)).Select(entry => $"{entry.Item} {entry.Count}"));
    }

    private static object? Calc(IReadOnlyList<object?> args)
    {
        try
        {
            return ExpressionEvaluator.Evaluate(Text(args, 0));
        }
        catch (FormatException failure)
        {
            throw new ArgumentException(failure.Message);
        }
    }

    private static object? Anagram(IReadOnlyList<object?> args)
    {
        var letters = args.Count > 1 && args[1] is not null ? Text(args, 1) : null;
        return letters is null
            ? string.Join('\n', AnagramFinder.Groups(Text(args, 0), 2).Select(group => string.Join(' ', group)))
            : string.Join('\n', AnagramFinder.Matching(Text(args, 0), letters, Flag(args, 2), 2));
    }
}
