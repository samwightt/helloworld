namespace Halcyon.Domain.Ranking;

/// <summary>The result of one contest between two players.</summary>
/// <param name="Winner">The winner, or the first player of a draw.</param>
/// <param name="Loser">The loser, or the second player of a draw.</param>
/// <param name="Draw">Whether the contest was drawn.</param>
internal sealed record MatchResult(string Winner, string Loser, bool Draw);

/// <summary>A player's rating and record.</summary>
/// <param name="Name">The player.</param>
/// <param name="Score">The rating on the Elo scale (400 points is a ten-to-one favourite).</param>
/// <param name="Games">How many contests the player took part in.</param>
/// <param name="Wins">How many were won.</param>
/// <param name="Draws">How many were drawn.</param>
/// <param name="Losses">How many were lost.</param>
internal sealed record PlayerRating(string Name, double Score, int Games, int Wins, int Draws, int Losses);

/// <summary>How ratings are worked out.</summary>
internal enum RatingMethod
{
    /// <summary>Elo: ratings move after each contest, in the order played, so recent form counts most.</summary>
    Elo,

    /// <summary>Bradley–Terry: the single set of strengths that makes all the results most likely, so order does not matter.</summary>
    BradleyTerry,
}

/// <summary>Rates players from the results of head-to-head contests.</summary>
internal static class PairwiseRatings
{
    /// <summary>The most contests.</summary>
    public const int MostResults = 50_000;

    /// <summary>The most players.</summary>
    public const int MostPlayers = 500;

    /// <summary>Reads results, one per line: <c>winner loser</c>, or <c>first second draw</c>. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The results in order.</returns>
    /// <exception cref="FormatException">A line is malformed, a player meets themself, or there are no results or too many.</exception>
    public static IReadOnlyList<MatchResult> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var results = new List<MatchResult>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var words = raw.Split('#')[0].Split([' ', '\t', ',', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            var draw = words.Length == 3 && words[2].Equals("draw", StringComparison.OrdinalIgnoreCase);
            if (words.Length is not (2 or 3) || (words.Length == 3 && !draw))
            {
                throw new FormatException($"Line {number}: expected 'winner loser' or 'first second draw'.");
            }

            if (words[0] == words[1])
            {
                throw new FormatException($"Line {number}: {words[0]} cannot play themself.");
            }

            results.Add(new MatchResult(words[0], words[1], draw));
        }

        if (results.Count is 0 or > MostResults)
        {
            throw new FormatException($"Give 1 to {MostResults} results, not {results.Count}.");
        }

        if (results.SelectMany(r => new[] { r.Winner, r.Loser }).Distinct().Count() > MostPlayers)
        {
            throw new FormatException($"At most {MostPlayers} players are accepted.");
        }

        return results;
    }

    /// <summary>Rates the players.</summary>
    /// <param name="results">The contests in the order they were played.</param>
    /// <param name="method">How to rate.</param>
    /// <param name="k">For Elo, the most a single contest can move a rating, positive.</param>
    /// <param name="start">The rating of a new player, and the average rating under Bradley–Terry.</param>
    /// <returns>Every player, highest rating first (ties by name).</returns>
    /// <exception cref="ArgumentException"><paramref name="k" /> is not positive.</exception>
    public static IReadOnlyList<PlayerRating> Rate(IReadOnlyList<MatchResult> results, RatingMethod method, double k = 32, double start = 1000)
    {
        if (k <= 0 || !double.IsFinite(k))
        {
            throw new ArgumentException("The K factor must be positive.");
        }

        var players = results.SelectMany(r => new[] { r.Winner, r.Loser }).Distinct().ToList();
        var scores = method == RatingMethod.Elo ? Elo(results, players, k, start) : BradleyTerry(results, players, start);
        return players
            .Select(p => new PlayerRating(
                p,
                scores[p],
                results.Count(r => r.Winner == p || r.Loser == p),
                results.Count(r => r.Winner == p && !r.Draw),
                results.Count(r => r.Draw && (r.Winner == p || r.Loser == p)),
                results.Count(r => r.Loser == p && !r.Draw)))
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.Name, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>Gives the chance that one rating beats another under the Elo model.</summary>
    /// <param name="rating">The first rating.</param>
    /// <param name="opponent">The second rating.</param>
    /// <returns>The expected score of the first, from 0 to 1 (a draw counts half).</returns>
    public static double ExpectedScore(double rating, double opponent) => 1 / (1 + Math.Pow(10, (opponent - rating) / 400));

    private static Dictionary<string, double> Elo(IReadOnlyList<MatchResult> results, List<string> players, double k, double start)
    {
        var ratings = players.ToDictionary(p => p, _ => start);
        foreach (var result in results)
        {
            var expected = ExpectedScore(ratings[result.Winner], ratings[result.Loser]);
            var actual = result.Draw ? 0.5 : 1;
            ratings[result.Winner] += k * (actual - expected);
            ratings[result.Loser] -= k * (actual - expected);
        }

        return ratings;
    }

    private static Dictionary<string, double> BradleyTerry(IReadOnlyList<MatchResult> results, List<string> players, double start)
    {
        // Every player also plays one drawn game against a virtual average opponent, so a player who has never won or lost still gets a finite strength.
        var index = players.Select((p, i) => (p, i)).ToDictionary(x => x.p, x => x.i);
        var n = players.Count;
        var credit = Enumerable.Repeat(0.5, n).ToArray();
        var games = new double[n, n];
        foreach (var r in results)
        {
            int a = index[r.Winner], b = index[r.Loser];
            credit[a] += r.Draw ? 0.5 : 1;
            credit[b] += r.Draw ? 0.5 : 0;
            games[a, b]++;
            games[b, a]++;
        }

        var strength = Enumerable.Repeat(1.0, n).ToArray();
        for (var round = 0; round < 1000; round++)
        {
            var next = new double[n];
            for (var i = 0; i < n; i++)
            {
                var denominator = 1 / (strength[i] + 1);
                for (var j = 0; j < n; j++)
                {
                    if (games[i, j] > 0)
                    {
                        denominator += games[i, j] / (strength[i] + strength[j]);
                    }
                }

                next[i] = credit[i] / denominator;
            }

            var scale = Math.Exp(next.Average(Math.Log));
            var change = 0.0;
            for (var i = 0; i < n; i++)
            {
                next[i] /= scale;
                change = Math.Max(change, Math.Abs(Math.Log(next[i] / strength[i])));
            }

            strength = next;
            if (change < 1e-10)
            {
                break;
            }
        }

        return players.ToDictionary(p => p, p => start + (400 * Math.Log10(strength[index[p]])));
    }
}
