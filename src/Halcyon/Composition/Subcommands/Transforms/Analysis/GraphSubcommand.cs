using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Graphs;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon graph</c>: reads a graph written as text (<c>A -&gt; B</c>, <c>A -- B : 3</c>) and puts it in dependency order, finds the cheapest
/// route between two nodes, groups the connected nodes, colours it, ranks its nodes by PageRank, finds its minimum spanning tree or its maximum flow.
/// </summary>
internal sealed class GraphSubcommand : TextInputSubcommand<(string Mode, string? From, string? To, bool Undirected, double Damping)>
{
    private const string Mode = "--mode";
    private const string From = "--from";
    private const string To = "--to";
    private const string Undirected = "--undirected";
    private const string Damping = "--damping";

    private static readonly NamedChoices<string> Modes = NamedChoices.Of("mode", "sort", "path", "components", "color", "rank", "mst", "flow");

    /// <inheritdoc />
    public override string Name => "graph";

    /// <inheritdoc />
    public override string Summary => "Order, route through, group, rank, span or push flow through a graph written as 'A -> B' lines.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon graph [<file> | -] [{Mode} {Modes.Usage}] [{From} <node> {To} <node> [{Undirected}]] [{Damping} <0-0.99>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Mode, From, To, Damping];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Undirected];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Mode, string? From, string? To, bool Undirected, double Damping) options, out string? problem)
    {
        options = default;
        parsed.TryGet(From, out var from);
        parsed.TryGet(To, out var to);
        if (!Modes.TryResolve(parsed, Mode, from is not null || to is not null ? "path" : "sort", out var mode, out problem))
        {
            return false;
        }

        if (mode is "path" or "flow" && (from is null || to is null))
        {
            problem = $"The {mode} mode needs {From} <node> and {To} <node>.";
            return false;
        }

        if (mode is not ("path" or "flow") && (from is not null || to is not null))
        {
            problem = $"{From} and {To} only apply to the path and flow modes.";
            return false;
        }

        if (mode != "path" && parsed.Has(Undirected))
        {
            problem = $"{Undirected} only applies to the path mode.";
            return false;
        }

        if (mode != "rank" && parsed.TryGet(Damping, out _))
        {
            problem = $"{Damping} only applies to the rank mode.";
            return false;
        }

        if (!parsed.TryGetBoundedDouble(Damping, 0, 0.99, 0.85, out var damping, out problem))
        {
            return false;
        }

        options = (mode, from, to, parsed.Has(Undirected), damping);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Mode, string? From, string? To, bool Undirected, double Damping) options, string text, SubcommandIo io)
    {
        try
        {
            var graph = TextGraph.Parse(text);
            switch (options.Mode)
            {
                case "sort":
                    foreach (var node in graph.TopologicalOrder())
                    {
                        io.Out.WriteLine(node);
                    }

                    return ExitCode.Success;
                case "components":
                    foreach (var group in graph.Components())
                    {
                        io.Out.WriteLine(string.Join(' ', group));
                    }

                    return ExitCode.Success;
                case "rank":
                    foreach (var (node, score) in graph.PageRank(options.Damping))
                    {
                        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{score:0.0000}  {node}"));
                    }

                    return ExitCode.Success;
                case "mst":
                    var (tree, total) = graph.MinimumSpanningForest();
                    foreach (var (a, b, weight) in tree)
                    {
                        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{a} -- {b} : {weight:0.##}"));
                    }

                    io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"total weight {total:0.##}"));
                    return ExitCode.Success;
                case "flow":
                    var (flow, carrying) = graph.MaximumFlow(options.From!, options.To!);
                    foreach (var (from, to, carried, capacity) in carrying)
                    {
                        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{from} -> {to} : {carried:0.##}/{capacity:0.##}"));
                    }

                    io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"maximum flow {flow:0.##}"));
                    return ExitCode.Success;
                case "color":
                    var colors = graph.Coloring();
                    io.Out.WriteLine($"{colors.Count} {(colors.Count == 1 ? "color" : "colors")}");
                    for (var color = 0; color < colors.Count; color++)
                    {
                        io.Out.WriteLine($"{color + 1}: {string.Join(' ', colors[color])}");
                    }

                    return ExitCode.Success;
                default:
                    if (graph.ShortestPath(options.From!, options.To!, options.Undirected) is not { } found)
                    {
                        io.Error.WriteLine($"halcyon graph: there is no route from '{options.From}' to '{options.To}'.");
                        return ExitCode.Failure;
                    }

                    io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{string.Join(" -> ", found.Route)} (cost {found.Cost:0.##})"));
                    return ExitCode.Success;
            }
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException or ArgumentException)
        {
            io.Error.WriteLine($"halcyon graph: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
