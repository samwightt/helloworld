using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon knn</c>: labels new points by a vote among their nearest labelled neighbours, and checks how well that works.</summary>
internal sealed class KnnSubcommand : TextInputSubcommand<(int K, IReadOnlyList<string> Queries)>
{
    private const string K = "-k";
    private const string At = "--at";
    private const int MostK = 99;

    /// <inheritdoc />
    public override string Name => "knn";

    /// <inheritdoc />
    public override string Summary => "Label new x,y points by a vote among their k nearest labelled neighbours.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon knn [<file> | -] [{K} <1-{MostK}>] [{At} <x,y>]...   (one 'x y label' line per training point)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [K];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [At];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int K, IReadOnlyList<string> Queries) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(K, 1, MostK, 3, out var k, out problem))
        {
            return false;
        }

        options = (k, [.. parsed.GetAll(At)]);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int K, IReadOnlyList<string> Queries) options, string text, SubcommandIo io)
    {
        try
        {
            var model = NearestNeighbours.Parse(text);
            if (options.K > model.Count - 1)
            {
                return SubcommandCatalog.Refuse(this, io, $"{K} can be at most {model.Count - 1} for {model.Count} points.");
            }

            foreach (var query in options.Queries)
            {
                var parts = query.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2
                    || !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                    || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
                    || !double.IsFinite(x) || !double.IsFinite(y))
                {
                    return SubcommandCatalog.Refuse(this, io, $"{At} needs 'x,y', not '{query}'.");
                }

                var verdict = model.Classify(x, y, options.K);
                io.Out.WriteLine($"({parts[0]}, {parts[1]}) -> {verdict.Label}  (votes: {string.Join(", ", verdict.Votes.Select(v => $"{v.Label} {v.Votes}"))})");
            }

            var accuracy = model.LeaveOneOutAccuracy(options.K);
            var (bestK, bestAccuracy) = model.BestK(15);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"leave-one-out accuracy at k={options.K}: {accuracy * 100:0.#}%; best k up to 15 is {bestK} ({bestAccuracy * 100:0.#}%)"));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
