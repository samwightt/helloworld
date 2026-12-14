using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.Combinatorics;

public class AssignmentProblemTests
{
    private static IReadOnlyList<IReadOnlyList<double>> Table(string text) => AssignmentProblem.Parse(text);

    [Fact]
    public void ItFindsTheCheapestPairing()
    {
        var result = AssignmentProblem.Solve(Table("4 1 3\n2 0 5\n3 2 2"));

        Assert.Equal(5, result.Total);
        Assert.Equal([1, 0, 2], result.Pairs.Select(p => p!.Value));
    }

    [Fact]
    public void MaximisingPicksTheBestGain()
    {
        var result = AssignmentProblem.Solve(Table("4 1 3\n2 0 5\n3 2 2"), maximize: true);

        Assert.Equal(11, result.Total);
    }

    [Fact]
    public void ItBeatsTheGreedyChoice()
    {
        var result = AssignmentProblem.Solve(Table("1 2\n1 100"));

        Assert.Equal(3, result.Total);
        Assert.Equal([1, 0], result.Pairs.Select(p => p!.Value));
    }

    [Fact]
    public void ItMatchesBruteForceOnRandomTables()
    {
        var random = new Random(3);
        for (var trial = 0; trial < 30; trial++)
        {
            var n = random.Next(2, 6);
            var table = Enumerable.Range(0, n).Select(_ => (IReadOnlyList<double>)Enumerable.Range(0, n).Select(_ => (double)random.Next(0, 20)).ToList()).ToList();

            Assert.Equal(BruteForce(table), AssignmentProblem.Solve(table).Total);
        }
    }

    [Fact]
    public void MoreColumnsThanRowsLeavesColumnsUnused()
    {
        var result = AssignmentProblem.Solve(Table("5 1 9\n2 8 1"));

        Assert.Equal(2, result.Total);
        Assert.Equal([1, 2], result.Pairs.Select(p => p!.Value));
    }

    [Fact]
    public void MoreRowsThanColumnsLeavesRowsOut()
    {
        var result = AssignmentProblem.Solve(Table("5 9\n1 9\n9 2"));

        Assert.Equal(3, result.Total);
        Assert.Equal([null, 0, 1], result.Pairs);
    }

    [Fact]
    public void NegativeCostsAreFine() => Assert.Equal(-7, AssignmentProblem.Solve(Table("-3 1\n2 -4")).Total);

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n3")]
    [InlineData("1 x")]
    [InlineData("1 NaN")]
    public void BadTablesAreRefused(string text) => Assert.Throws<FormatException>(() => Table(text));

    [Fact]
    public void RaggedTablesAreRefusedBySolve() => Assert.Throws<ArgumentException>(() => AssignmentProblem.Solve([[1.0, 2.0], [3.0]]));

    private static double BruteForce(IReadOnlyList<IReadOnlyList<double>> table)
    {
        var n = table.Count;
        return Permutations(Enumerable.Range(0, n).ToList()).Min(p => p.Select((c, r) => table[r][c]).Sum());
    }

    private static IEnumerable<List<int>> Permutations(List<int> items)
    {
        if (items.Count <= 1)
        {
            yield return items;
            yield break;
        }

        for (var i = 0; i < items.Count; i++)
        {
            var rest = items.Where((_, j) => j != i).ToList();
            foreach (var tail in Permutations(rest))
            {
                yield return [items[i], .. tail];
            }
        }
    }
}
