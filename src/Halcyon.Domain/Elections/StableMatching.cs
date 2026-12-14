namespace Halcyon.Domain.Elections;

/// <summary>One matched pair and how each side ranks the other.</summary>
/// <param name="First">The member of the first group.</param>
/// <param name="Second">The member of the second group.</param>
/// <param name="FirstRank">Where the first ranks the second, 1 being their top choice.</param>
/// <param name="SecondRank">Where the second ranks the first, 1 being their top choice.</param>
internal sealed record MatchedPair(string First, string Second, int FirstRank, int SecondRank);

/// <summary>The stable marriage problem: two equal-sized groups, each member ranking everyone in the other group, matched with the Gale-Shapley algorithm so that no two people would both rather be with each other than with their partners.</summary>
internal sealed class StableMatching
{
    /// <summary>The most members of one group.</summary>
    public const int MostMembers = 200;

    private readonly Dictionary<string, string[]> first;
    private readonly Dictionary<string, string[]> second;

    private StableMatching(Dictionary<string, string[]> first, Dictionary<string, string[]> second)
    {
        this.first = first;
        this.second = second;
    }

    /// <summary>Gets the size of each group.</summary>
    public int Size => first.Count;

    /// <summary>Reads the two groups' preferences.</summary>
    /// <param name="text">Two blocks of lines separated by a blank line; each line is <c>name: choice &gt; choice &gt; ...</c>, listing everyone in the other block. <c>#</c> starts a comment.</param>
    /// <returns>The problem.</returns>
    /// <exception cref="FormatException">The text is not two consistent blocks: a bad line, a duplicate name, groups of different sizes, or a list that does not name everyone in the other group exactly once.</exception>
    public static StableMatching Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var blocks = new List<List<(string Name, string[] Choices)>> { new() };
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0)
            {
                if (blocks[^1].Count > 0)
                {
                    blocks.Add([]);
                }

                continue;
            }

            var colon = line.IndexOf(':', StringComparison.Ordinal);
            var choices = colon < 0 ? [] : line[(colon + 1)..].Split('>', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (colon <= 0 || choices.Length == 0)
            {
                throw new FormatException($"'{line}' should look like 'name: choice > choice'.");
            }

            blocks[^1].Add((line[..colon].Trim(), choices));
        }

        blocks.RemoveAll(block => block.Count == 0);
        if (blocks.Count != 2)
        {
            throw new FormatException("Give two groups of preferences separated by a blank line.");
        }

        if (blocks[0].Count != blocks[1].Count)
        {
            throw new FormatException($"The groups differ in size ({blocks[0].Count} and {blocks[1].Count}).");
        }

        if (blocks[0].Count > MostMembers)
        {
            throw new FormatException($"Each group can have at most {MostMembers} members.");
        }

        var firstMap = ToMap(blocks[0]);
        var secondMap = ToMap(blocks[1]);
        Check(firstMap, secondMap);
        Check(secondMap, firstMap);
        return new StableMatching(firstMap, secondMap);
    }

    /// <summary>Finds the stable matching best for the group that proposes.</summary>
    /// <param name="secondProposes"><see langword="true" /> to let the second group propose, which favours them.</param>
    /// <returns>One pair per member, in the order the first group was listed.</returns>
    public IReadOnlyList<MatchedPair> Solve(bool secondProposes)
    {
        var partner = secondProposes ? Invert(Propose(second, first)) : Propose(first, second);
        return [.. first.Keys.Select(name => new MatchedPair(name, partner[name], first[name].ToList().IndexOf(partner[name]) + 1, second[partner[name]].ToList().IndexOf(name) + 1))];
    }

    /// <summary>Checks a matching for pairs who would both rather be together.</summary>
    /// <param name="pairs">A full matching.</param>
    /// <returns>The pairs <c>(first, second)</c> who each prefer the other to their partner; empty when the matching is stable.</returns>
    public IReadOnlyList<(string First, string Second)> BlockingPairs(IReadOnlyList<MatchedPair> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        var partnerOfFirst = pairs.ToDictionary(pair => pair.First, pair => pair.Second);
        var partnerOfSecond = pairs.ToDictionary(pair => pair.Second, pair => pair.First);
        var blocking = new List<(string, string)>();
        foreach (var (a, choices) in first)
        {
            foreach (var b in choices.TakeWhile(choice => choice != partnerOfFirst[a]))
            {
                if (Array.IndexOf(second[b], a) < Array.IndexOf(second[b], partnerOfSecond[b]))
                {
                    blocking.Add((a, b));
                }
            }
        }

        return blocking;
    }

    private static Dictionary<string, string[]> ToMap(List<(string Name, string[] Choices)> block)
    {
        var map = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var (name, choices) in block)
        {
            if (!map.TryAdd(name, choices))
            {
                throw new FormatException($"'{name}' is listed twice.");
            }
        }

        return map;
    }

    private static void Check(Dictionary<string, string[]> group, Dictionary<string, string[]> others)
    {
        foreach (var (name, choices) in group)
        {
            if (others.ContainsKey(name))
            {
                throw new FormatException($"'{name}' appears in both groups.");
            }

            if (choices.Length != others.Count || choices.Distinct().Count() != choices.Length || choices.Any(choice => !others.ContainsKey(choice)))
            {
                throw new FormatException($"{name} must rank each of {string.Join(", ", others.Keys)} exactly once.");
            }
        }
    }

    private static Dictionary<string, string> Propose(Dictionary<string, string[]> proposers, Dictionary<string, string[]> receivers)
    {
        var next = proposers.Keys.ToDictionary(name => name, _ => 0);
        var holding = new Dictionary<string, string>();
        var free = new Queue<string>(proposers.Keys);
        while (free.TryDequeue(out var proposer))
        {
            var target = proposers[proposer][next[proposer]++];
            if (!holding.TryGetValue(target, out var current))
            {
                holding[target] = proposer;
            }
            else if (Array.IndexOf(receivers[target], proposer) < Array.IndexOf(receivers[target], current))
            {
                holding[target] = proposer;
                free.Enqueue(current);
            }
            else
            {
                free.Enqueue(proposer);
            }
        }

        return holding.ToDictionary(pair => pair.Value, pair => pair.Key);
    }

    private static Dictionary<string, string> Invert(Dictionary<string, string> map) => map.ToDictionary(pair => pair.Value, pair => pair.Key);
}
