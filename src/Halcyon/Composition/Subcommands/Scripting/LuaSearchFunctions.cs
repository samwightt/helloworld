using Halcyon.Domain.Text.Digesting;
using Halcyon.Domain.Text.Ladders;
using Halcyon.Domain.Text.Markdown;
using Halcyon.Domain.Text.Similarity;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that summarise, search or convert a text: the Lua counterparts of <c>digest</c>, <c>fuzzy</c>, <c>ladder</c> and <c>markdown</c>.</summary>
internal static class LuaSearchFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("digest", args => string.Join(' ', TextDigester.Digest(Text(args, 0), Optional(args, 1, 3)))),
        new("fuzzy", Fuzzy),
        new("simhash", args => Guard(() => SimHash.Of(Text(args, 0), CountOr(args, 1, 2)).ToString("x16", System.Globalization.CultureInfo.InvariantCulture))),
        new("simhash_distance", args => Guard(() => (double)SimHash.Distance(SimHash.Of(Text(args, 0), CountOr(args, 2, 2)), SimHash.Of(Text(args, 1), CountOr(args, 2, 2))))),
        new("ladder", Ladder),
        new("markdown", Markdown),
    ];

    private static int Optional(IReadOnlyList<object?> args, int index, int fallback) =>
        args.Count > index && args[index] is not null ? Count(args, index) : fallback;

    private static object? Fuzzy(IReadOnlyList<object?> args)
    {
        var lines = Text(args, 0).Split('\n').Select(line => line.TrimEnd('\r'));
        return string.Join('\n', FuzzyMatcher.Rank(lines, Text(args, 1), Optional(args, 2, 3), Flag(args, 3)).Select(match => match.Line));
    }

    private static object? Ladder(IReadOnlyList<object?> args)
    {
        var words = Text(args, 0).Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var ladder = WordLadder.Find(words, Text(args, 1), Text(args, 2));
        return ladder is null ? throw new ArgumentException("no ladder between those words through that word list.") : string.Join(" -> ", ladder);
    }

    private static object? Markdown(IReadOnlyList<object?> args)
    {
        IMarkdownRenderer renderer = TextOr(args, 1, "html").ToLowerInvariant() switch
        {
            "html" => new HtmlMarkdownRenderer(),
            "text" => new PlainMarkdownRenderer(),
            var other => throw new ArgumentException($"unknown format '{other}'. Choose one of: html, text."),
        };
        return MarkdownConverter.Convert(Text(args, 0), renderer);
    }
}
