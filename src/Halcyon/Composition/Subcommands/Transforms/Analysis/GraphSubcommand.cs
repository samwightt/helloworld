using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Graphs;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon graph</c>: reads a graph written as text (<c>A -&gt; B</c>, <c>A -- B : 3</c>) and puts it in dependency order, finds the cheapest
/// route between two nodes, or groups the connected nodes.
/// </summary>
internal sealed class GraphSubcommand : TextInputSubcommand<(string Mode, string? From, string? To, bool Undirected)>
{
    private const string Mode = "--mode";
    private const string From = "--from";
    private const string To = "--to";
    private const string Undirected = "--undirected";

    private static readonly NamedChoices<string> Modes = NamedChoices.Of("mode", "sort", "path", "components", "color");

    /// <inheritdoc />
    public override string Name => "graph";

    /// <inheritdoc />
    public override string Summary => "Order, route through or group a graph written as 'A -> B' lines.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon graph [<file> | -] [{Mode} {Modes.Usage}] [{From} <node> {To} <node> [{Undirected}]]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Mode, From, To];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Undirected];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Mode, string? From, string? To, bool Undirected) options, out string? problem)
    {
        options = default;
        parsed.TryGet(From, out var from);
        parsed.TryGet(To, out var to);
        if (!Modes.TryResolve(parsed, Mode, from is not null || to is not null ? "path" : "sort", out var mode, out problem))
        {
            return false;
        }

        if (mode == "path" && (from is null || to is null))
        {
            problem = $"The path mode needs {From} <node> and {To} <node>.";
            return false;
        }

        if (mode != "path" && (from is not null || to is not null || parsed.Has(Undirected)))
        {
            problem = $"{From}, {To} and {Undirected} only apply to the path mode.";
            return false;
        }

        options = (mode, from, to, parsed.Has(Undirected));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Mode, string? From, string? To, bool Undirected) options, string text, SubcommandIo io)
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
