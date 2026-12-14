using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class LinearProgramTests
{
    private static LinearSolution Solve(string text) => LinearProgram.Parse(text).Solve();

    [Fact]
    public void ItMaximisesTheTextbookExample()
    {
        var solution = Solve("max 3 2\n1 1 <= 4\n1 3 <= 6\n");

        Assert.Equal(LinearOutcome.Optimal, solution.Outcome);
        Assert.Equal(12, solution.Objective, 9);
        Assert.Equal([4.0, 0.0], solution.Values.Select(v => Math.Round(v, 9)));
    }

    [Fact]
    public void ItFindsACornerWithBothVariables()
    {
        var solution = Solve("max 5 4\n6 4 <= 24\n1 2 <= 6\n");

        Assert.Equal(21, solution.Objective, 9);
        Assert.Equal(3, solution.Values[0], 9);
        Assert.Equal(1.5, solution.Values[1], 9);
    }

    [Fact]
    public void ItMinimisesWithAtLeastConstraints()
    {
        var solution = Solve("min 2 3\n1 1 >= 4\n1 3 >= 6\n");

        Assert.Equal(LinearOutcome.Optimal, solution.Outcome);
        Assert.Equal(9, solution.Objective, 9);
        Assert.Equal(3, solution.Values[0], 9);
        Assert.Equal(1, solution.Values[1], 9);
    }

    [Fact]
    public void EqualityConstraintsAreHonoured()
    {
        var solution = Solve("max 1 1\n1 1 = 5\n1 0 <= 2\n");

        Assert.Equal(5, solution.Objective, 9);
        Assert.Equal(5, solution.Values.Sum(), 9);
        Assert.True(solution.Values[0] <= 2 + 1e-9);
    }

    [Fact]
    public void ANegativeLimitIsHandled()
    {
        var solution = Solve("min 1 1\n-1 -1 <= -3\n");

        Assert.Equal(3, solution.Objective, 9);
    }

    [Fact]
    public void ContradictoryConstraintsAreInfeasible() => Assert.Equal(LinearOutcome.Infeasible, Solve("max 1\n1 <= 2\n1 >= 5\n").Outcome);

    [Fact]
    public void AnOpenObjectiveIsUnbounded()
    {
        Assert.Equal(LinearOutcome.Unbounded, Solve("max 1 1\n1 -1 <= 3\n").Outcome);
        Assert.Equal(LinearOutcome.Unbounded, Solve("max 1\n").Outcome);
    }

    [Fact]
    public void MinimisingWithoutConstraintsStaysAtZero()
    {
        var solution = Solve("min 2 5\n");

        Assert.Equal(0, solution.Objective);
    }

    [Fact]
    public void ADegenerateProgramDoesNotCycle()
    {
        var solution = Solve("max 10 -57 -9 -24\n0.5 -5.5 -2.5 9 <= 0\n0.5 -1.5 -0.5 1 <= 0\n1 0 0 0 <= 1\n");

        Assert.Equal(LinearOutcome.Optimal, solution.Outcome);
        Assert.Equal(1, solution.Objective, 6);
    }

    [Fact]
    public void RedundantEqualitiesAreFine() => Assert.Equal(4, Solve("max 1 0\n1 0 = 4\n2 0 = 8\n").Objective, 9);

    [Theory]
    [InlineData("")]
    [InlineData("maybe 1 2")]
    [InlineData("max 1 x")]
    [InlineData("max 1 2\n1 2")]
    [InlineData("max 1 2\n1 2 <= x")]
    [InlineData("max 1 2\n1 2 <= 3 4")]
    public void BadProgramsAreRefused(string text) => Assert.Throws<FormatException>(() => LinearProgram.Parse(text));

    [Fact]
    public void WrongCoefficientCountsAreRefused() => Assert.Throws<ArgumentException>(() => LinearProgram.Parse("max 1 2\n1 <= 3"));
}
