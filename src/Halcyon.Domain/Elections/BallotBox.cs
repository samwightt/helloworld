using System.Text.RegularExpressions;

namespace Halcyon.Domain.Elections;

/// <summary>The outcome of counting an election.</summary>
/// <param name="Winner">The winner, or <see langword="null" /> when the method found none (a tie, or no Condorcet winner).</param>
/// <param name="Report">The count, one line per fact, for showing to a person.</param>
internal sealed record ElectionResult(string? Winner, IReadOnlyList<string> Report);

/// <summary>A pile of ranked ballots, counted by a choice of voting methods.</summary>
internal sealed partial class BallotBox
{
    private readonly List<(IReadOnlyList<string> Ranking, int Weight)> _ballots;

    private BallotBox(List<(IReadOnlyList<string> Ranking, int Weight)> ballots)
    {
        _ballots = ballots;
        Candidates = ballots.SelectMany(ballot => ballot.Ranking).Distinct().Order(StringComparer.Ordinal).ToArray();
    }

    /// <summary>Gets every candidate named on any ballot, alphabetically.</summary>
    public IReadOnlyList<string> Candidates { get; }

    /// <summary>Gets the number of ballots, counting repeats.</summary>
    public int Count => _ballots.Sum(ballot => ballot.Weight);

    /// <summary>Reads ballots.</summary>
    /// <param name="text">One ballot per line, candidates in order of preference separated by <c>&gt;</c> or commas, optionally prefixed by a number of identical ballots as <c>12: A &gt; B &gt; C</c>. Blank lines and lines starting with <c>#</c> are ignored. A ballot need not rank everyone.</param>
    /// <returns>The ballot box.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A ballot ranks the same candidate twice, has an empty ranking, or has a zero count; or there are no ballots at all.</exception>
    public static BallotBox Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var ballots = new List<(IReadOnlyList<string>, int)>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var weight = 1;
            if (WeightPattern().Match(line) is { Success: true } prefix)
            {
                weight = int.TryParse(prefix.Groups[1].Value, out var parsed) && parsed > 0 ? parsed : throw new FormatException($"Line {number}: the ballot count must be a positive whole number.");
                line = line[prefix.Length..];
            }

            var ranking = line.Split(['>', ','], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (ranking.Length == 0)
            {
                throw new FormatException($"Line {number}: the ballot ranks nobody.");
            }

            if (ranking.Distinct().Count() != ranking.Length)
            {
                throw new FormatException($"Line {number}: a candidate is ranked twice.");
            }

            ballots.Add((ranking, weight));
        }

        return ballots.Count == 0 ? throw new FormatException("There are no ballots.") : new BallotBox(ballots);
    }

    /// <summary>Counts first choices only.</summary>
    /// <returns>The candidate with most first choices (<see langword="null" /> on a tie for first), and each candidate's tally.</returns>
    public ElectionResult Plurality()
    {
        var tally = Candidates.ToDictionary(candidate => candidate, _ => 0);
        foreach (var (ranking, weight) in _ballots)
        {
            tally[ranking[0]] += weight;
        }

        return Finish(tally, "first choices");
    }

    /// <summary>Counts by Borda points: with n candidates a first place scores n-1, second n-2 and so on, and unranked candidates score 0.</summary>
    /// <returns>The highest scorer (<see langword="null" /> on a tie), and every score.</returns>
    public ElectionResult Borda()
    {
        var tally = Candidates.ToDictionary(candidate => candidate, _ => 0);
        foreach (var (ranking, weight) in _ballots)
        {
            for (var place = 0; place < ranking.Count; place++)
            {
                tally[ranking[place]] += weight * (Candidates.Count - 1 - place);
            }
        }

        return Finish(tally, "points");
    }

    /// <summary>Counts by instant runoff: repeatedly count each ballot for its highest remaining choice and drop the last-placed candidate until someone has a majority of the ballots still in play.</summary>
    /// <returns>The winner and a report of every round. When candidates tie for last, the alphabetically last of them is dropped.</returns>
    public ElectionResult InstantRunoff()
    {
        var remaining = Candidates.ToList();
        var report = new List<string>();
        for (var round = 1; ; round++)
        {
            var tally = remaining.ToDictionary(candidate => candidate, _ => 0);
            foreach (var (ranking, weight) in _ballots)
            {
                if (ranking.FirstOrDefault(remaining.Contains) is { } choice)
                {
                    tally[choice] += weight;
                }
            }

            var live = tally.Values.Sum();
            report.Add($"round {round}: " + string.Join(", ", tally.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key} {pair.Value}")));
            var top = tally.MaxBy(pair => pair.Value);
            if (live > 0 && top.Value * 2 > live)
            {
                report.Add($"{top.Key} wins with {top.Value} of {live} ballots in play");
                return new ElectionResult(top.Key, report);
            }

            if (remaining.Count == 1 || tally.Values.Distinct().Count() == 1)
            {
                var leaders = tally.Where(pair => pair.Value == top.Value).Select(pair => pair.Key).Order(StringComparer.Ordinal).ToArray();
                report.Add(leaders.Length == 1 ? $"{leaders[0]} wins" : $"tie between {string.Join(", ", leaders)}");
                return new ElectionResult(leaders.Length == 1 ? leaders[0] : null, report);
            }

            var last = tally.Values.Min();
            var dropped = tally.Where(pair => pair.Value == last).Select(pair => pair.Key).Order(StringComparer.Ordinal).Last();
            report.Add($"{dropped} is eliminated");
            remaining.Remove(dropped);
        }
    }

    /// <summary>Compares every pair of candidates head to head.</summary>
    /// <returns>The Condorcet winner (the candidate who beats every other, or <see langword="null" /> if there is none) and each pairwise result with each candidate's number of pairwise wins (their Copeland score).</returns>
    public ElectionResult Condorcet()
    {
        var wins = Candidates.ToDictionary(candidate => candidate, _ => 0);
        var report = new List<string>();
        for (var first = 0; first < Candidates.Count; first++)
        {
            for (var second = first + 1; second < Candidates.Count; second++)
            {
                var (a, b) = (Candidates[first], Candidates[second]);
                var (forA, forB) = Prefer(a, b);
                report.Add(forA == forB ? $"{a} vs {b}: {forA}-{forB} (tie)" : $"{a} vs {b}: {forA}-{forB} ({(forA > forB ? a : b)} wins)");
                if (forA > forB)
                {
                    wins[a]++;
                }
                else if (forB > forA)
                {
                    wins[b]++;
                }
            }
        }

        var winner = wins.Where(pair => pair.Value == Candidates.Count - 1).Select(pair => pair.Key).FirstOrDefault();
        report.Add(winner is null ? "no Condorcet winner" : $"{winner} beats every other candidate");
        return new ElectionResult(winner, report);
    }

    private (int First, int Second) Prefer(string a, string b)
    {
        int forA = 0, forB = 0;
        foreach (var (ranking, weight) in _ballots)
        {
            var indexA = ranking.ToList().IndexOf(a);
            var indexB = ranking.ToList().IndexOf(b);
            if (indexA >= 0 && (indexB < 0 || indexA < indexB))
            {
                forA += weight;
            }
            else if (indexB >= 0 && (indexA < 0 || indexB < indexA))
            {
                forB += weight;
            }
        }

        return (forA, forB);
    }

    private static ElectionResult Finish(Dictionary<string, int> tally, string unit)
    {
        var ranked = tally.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal).ToArray();
        var leaders = ranked.Where(pair => pair.Value == ranked[0].Value).ToArray();
        var report = ranked.Select(pair => $"{pair.Key}: {pair.Value} {unit}").ToList();
        report.Add(leaders.Length == 1 ? $"{leaders[0].Key} wins" : $"tie between {string.Join(", ", leaders.Select(pair => pair.Key))}");
        return new ElectionResult(leaders.Length == 1 ? leaders[0].Key : null, report);
    }

    [GeneratedRegex(@"^(\d+)\s*[:x]\s*")]
    private static partial Regex WeightPattern();
}
