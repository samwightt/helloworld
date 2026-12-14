using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class NonogramSolverTests
{
    [Fact]
    public void ItReadsThePrintedClues()
    {
        var puzzle = Nonogram.FromPicture(["#.#", ".##", "###"]);

        var clues = NonogramClues.Parse(puzzle.Render(false));

        Assert.Equal(puzzle.RowClues(), clues.Rows);
        Assert.Equal(puzzle.ColumnClues(), clues.Columns);
    }

    [Fact]
    public void ASolvedGridReadsAsTheSamePuzzle()
    {
        var puzzle = Nonogram.FromPicture(["#.#", ".##", "###"]);

        Assert.Equal(puzzle.RowClues(), NonogramClues.Parse(puzzle.Render(true)).Rows);
    }

    [Fact]
    public void ItSolvesAUniquePuzzle()
    {
        var puzzle = Nonogram.FromPicture(["#.#.#", "#####", ".#.#.", "..#..", "##.##"]);

        var outcome = NonogramSolver.Solve(NonogramClues.Parse(puzzle.Render(false)));

        Assert.Equal(["#.#.#", "#####", ".#.#.", "..#..", "##.##"], outcome.Picture);
        Assert.True(outcome.Unique);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void ItSolvesRandomPuzzlesToSomethingWithTheSameClues(int seed)
    {
        var puzzle = Nonogram.Random(9, 8, 0.55, new Random(seed));

        var outcome = NonogramSolver.Solve(NonogramClues.Parse(puzzle.Render(false)));

        Assert.NotNull(outcome.Picture);
        var solved = Nonogram.FromPicture(outcome.Picture);
        Assert.Equal(puzzle.RowClues(), solved.RowClues());
        Assert.Equal(puzzle.ColumnClues(), solved.ColumnClues());
    }

    [Fact]
    public void AnAmbiguousPuzzleIsReportedAsSuch()
    {
        // A diagonal and its mirror image have the same clues.
        var outcome = NonogramSolver.Solve(NonogramClues.Parse(Nonogram.FromPicture(["#.", ".#"]).Render(false)));

        Assert.NotNull(outcome.Picture);
        Assert.False(outcome.Unique);
    }

    [Fact]
    public void AnImpossiblePuzzleHasNoSolution() =>
        Assert.Null(NonogramSolver.Solve(new NonogramClues([[2], [0]], [[2], [0]])).Picture);

    [Theory]
    [InlineData("")]
    [InlineData("no grid here")]
    [InlineData("  1\n+---\n1 | .")]
    public void MalformedPuzzlesAreRejected(string text) => Assert.Throws<FormatException>(() => NonogramClues.Parse(text));

    [Fact]
    public void ClueTotalsThatDisagreeAreRejected()
    {
        var text = Nonogram.FromPicture(["##", ".."]).Render(false).Replace("2 |", "1 |");

        Assert.Throws<FormatException>(() => NonogramClues.Parse(text));
    }
}
