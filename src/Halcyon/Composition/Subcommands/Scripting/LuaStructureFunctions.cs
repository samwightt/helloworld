using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Elections;
using Halcyon.Domain.Graphs;
using Halcyon.Domain.Text.Huffman;
using Halcyon.Scripting.Lua;
using static Halcyon.Composition.Subcommands.Scripting.LuaArguments;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>The <c>halcyon.*</c> functions that analyse structured text (graphs, ballots, matrices, codes): the Lua counterparts of <c>graph</c>, <c>elect</c>, <c>matrix</c> and <c>huffman</c>.</summary>
internal static class LuaStructureFunctions
{
    /// <summary>Gets the functions, in the order they are documented.</summary>
    public static IReadOnlyList<LuaFunction> All { get; } =
    [
        new("graph", args => Guard(() => Graph(args))),
        new("elect", args => Guard(() => Elect(args))),
        new("matrix", args => Guard(() => Matrix(args))),
        new("huffman", args => Guard(() => Huffman(args))),
    ];

    private static object? Graph(IReadOnlyList<object?> args)
    {
        var graph = TextGraph.Parse(Text(args, 0));
        switch (TextOr(args, 1, "sort").ToLowerInvariant())
        {
            case "sort":
                return string.Join('\n', graph.TopologicalOrder());
            case "components":
                return string.Join('\n', graph.Components().Select(group => string.Join(' ', group)));
            case "path":
                var found = graph.ShortestPath(Text(args, 2), Text(args, 3), Flag(args, 4))
                    ?? throw new ArgumentException($"there is no route from '{Text(args, 2)}' to '{Text(args, 3)}'.");
                return string.Create(CultureInfo.InvariantCulture, $"{string.Join(" -> ", found.Route)} (cost {found.Cost:0.##})");
            case var other:
                throw new ArgumentException($"unknown mode '{other}'. Choose one of: sort, path, components.");
        }
    }

    private static object? Elect(IReadOnlyList<object?> args)
    {
        var box = BallotBox.Parse(Text(args, 0));
        var result = TextOr(args, 1, "irv").ToLowerInvariant() switch
        {
            "irv" => box.InstantRunoff(),
            "plurality" => box.Plurality(),
            "borda" => box.Borda(),
            "condorcet" => box.Condorcet(),
            var other => throw new ArgumentException($"unknown method '{other}'. Choose one of: irv, plurality, borda, condorcet."),
        };
        return string.Join('\n', result.Report);
    }

    private static object? Matrix(IReadOnlyList<object?> args)
    {
        var matrix = Halcyon.Domain.Calculation.Matrix.Parse(Text(args, 0));
        var power = args.Count > 2 && args[2] is not null ? Count(args, 2) : 2;
        return TextOr(args, 1, "show").ToLowerInvariant() switch
        {
            "show" => string.Join('\n', matrix.Render()),
            "det" => matrix.Determinant().ToString(),
            "rank" => matrix.ReducedRowEchelon().Rank.ToString(CultureInfo.InvariantCulture),
            "rref" => string.Join('\n', matrix.ReducedRowEchelon().Reduced.Render()),
            "inverse" => string.Join('\n', matrix.Inverse().Render()),
            "transpose" => string.Join('\n', matrix.Transpose().Render()),
            "power" => string.Join('\n', matrix.Power(power).Render()),
            var other => throw new ArgumentException($"unknown operation '{other}'. Choose one of: show, det, inverse, transpose, rank, rref, power."),
        };
    }

    private static object? Huffman(IReadOnlyList<object?> args) =>
        string.Join('\n', HuffmanCode.For(Text(args, 0)).Table.Select(entry => $"{entry.Symbol} {entry.Count} {entry.Bits}"));

    private static object? Guard(Func<object?> action)
    {
        try
        {
            return action();
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException or DivideByZeroException)
        {
            throw new ArgumentException(failure.Message);
        }
    }
}
