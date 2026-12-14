using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Graphs;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon chain</c>: reads a weighted graph as a Markov chain and finds its long-run shares, where a walker is after some steps, or a random walk through it.</summary>
internal sealed class ChainSubcommand : TextInputSubcommand<(string? From, int? Steps, int? Walk, int Seed)>
{
    private const string From = "--from";
    private const string Steps = "--steps";
    private const string Walk = "--walk";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "chain";

    /// <inheritdoc />
    public override string Summary => "Read a weighted graph as a Markov chain: long-run shares, distribution after n steps, or a random walk.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon chain [<file> | -] [{From} <node>] [{Steps} <n> | {Walk} <n>] [{Seed} <n>]   (graph lines such as 'sunny -> rainy : 0.3')";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, Steps, Walk, Seed];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string? From, int? Steps, int? Walk, int Seed) options, out string? problem)
    {
        options = default;
        parsed.TryGet(From, out var from);
        if (!parsed.TryGetNumber(Steps, out var steps, out problem)
            || !parsed.TryGetNumber(Walk, out var walk, out problem)
            || !parsed.TryGetSeed(Seed, out var seed, out problem))
        {
            return false;
        }

        if (steps is not null && walk is not null)
        {
            problem = $"Give {Steps} or {Walk}, not both.";
            return false;
        }

        if ((steps is not null || walk is not null) && from is null)
        {
            problem = $"{Steps} and {Walk} need a starting node: {From} <node>.";
            return false;
        }

        if (steps is < 0 or > TransitionModel.MostSteps || walk is < 0 or > TransitionModel.MostWalk)
        {
            problem = $"{Steps} must be 0 to {TransitionModel.MostSteps} and {Walk} 0 to {TransitionModel.MostWalk}.";
            return false;
        }

        options = (from, steps, walk, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string? From, int? Steps, int? Walk, int Seed) options, string text, SubcommandIo io)
    {
        try
        {
            var chain = TransitionModel.From(TextGraph.Parse(text));
            if (options.Walk is { } length)
            {
                io.Out.WriteLine(string.Join(" -> ", chain.Walk(options.From!, length, new Random(options.Seed))));
                return ExitCode.Success;
            }

            var shares = options.Steps is { } steps ? chain.After(options.From!, steps) : chain.Stationary();
            io.Out.WriteLine(TextChart.Bars([.. chain.Nodes.Select((node, i) => new DataPoint(node, Math.Round(shares[i] * 100, 1)))], 40, '#'));
            io.Out.WriteLine(options.Steps is { } n
                ? $"percent of the time on each node after {n} step(s) from {options.From}"
                : "long-run percent of the time on each node");
            if (chain.AbsorbingNodes() is { Count: > 0 } absorbing)
            {
                io.Out.WriteLine($"absorbing (never left): {string.Join(", ", absorbing)}");
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
