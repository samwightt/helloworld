using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Ranking;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon rate</c>: ranks players from the results of head-to-head contests with Elo or Bradley–Terry ratings.</summary>
internal sealed class RateSubcommand : TextInputSubcommand<(RatingMethod Method, double K, double Start)>
{
    private const string Method = "--method";
    private const string K = "-k";
    private const string Start = "--start";

    private static readonly NamedChoices<RatingMethod> Methods = new("method", ("elo", RatingMethod.Elo), ("bt", RatingMethod.BradleyTerry));

    /// <inheritdoc />
    public override string Name => "rate";

    /// <inheritdoc />
    public override string Summary => "Rank players from head-to-head results with Elo or Bradley-Terry ratings.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon rate [<file> | -] [{Method} {Methods.Usage}] [{K} <x>] [{Start} <x>]   (one 'winner loser' or 'first second draw' per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, K, Start];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (RatingMethod Method, double K, double Start) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, RatingMethod.Elo, out var method, out problem)
            || !parsed.TryGetBoundedDouble(K, 0.1, 1000, 32, out var k, out problem)
            || !parsed.TryGetBoundedDouble(Start, 0, 100_000, 1000, out var start, out problem))
        {
            return false;
        }

        options = (method, k, start);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((RatingMethod Method, double K, double Start) options, string text, SubcommandIo io)
    {
        try
        {
            var ratings = PairwiseRatings.Rate(PairwiseRatings.Parse(text), options.Method, options.K, options.Start);
            var width = ratings.Max(r => r.Name.Length);
            io.Out.WriteLine($"{"#",-3} {"player".PadRight(width)}  rating  games  W-D-L");
            for (var i = 0; i < ratings.Count; i++)
            {
                var r = ratings[i];
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{i + 1,-3} {r.Name.PadRight(width)}  {r.Score,6:0}  {r.Games,5}  {r.Wins}-{r.Draws}-{r.Losses}"));
            }

            if (ratings.Count >= 2)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{ratings[0].Name} is expected to beat {ratings[^1].Name} {PairwiseRatings.ExpectedScore(ratings[0].Score, ratings[^1].Score) * 100:0.#}% of the time"));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
