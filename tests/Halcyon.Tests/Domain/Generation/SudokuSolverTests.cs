using Halcyon.Domain.Generation;

namespace Halcyon.Tests.Domain.Generation;

public class SudokuSolverTests
{
    [Fact]
    public void ItSolvesAGeneratedPuzzleBackToItsSolution()
    {
        var sudoku = Sudoku.Create(30, new Random(5));

        var outcome = SudokuSolver.Solve(sudoku.Puzzle);

        Assert.NotNull(outcome.Solution);
        Assert.Equal(sudoku.Solution, outcome.Solution);
    }

    [Fact]
    public void ItReadsADrawnGridBack()
    {
        var sudoku = Sudoku.Create(30, new Random(5));

        Assert.Equal(sudoku.Puzzle, SudokuSolver.Parse(Sudoku.Render(sudoku.Puzzle)));
    }

    [Fact]
    public void AnEmptyGridHasManySolutions()
    {
        var outcome = SudokuSolver.Solve(SudokuSolver.Parse(new string('.', 81)));

        Assert.NotNull(outcome.Solution);
        Assert.False(outcome.Unique);
    }

    [Fact]
    public void AUniquePuzzleIsReportedAsUnique()
    {
        var solved = SudokuSolver.Solve(SudokuSolver.Parse(new string('.', 81))).Solution!.ToArray();
        solved[0] = 0;

        var outcome = SudokuSolver.Solve(solved);

        Assert.True(outcome.Unique);
    }

    [Fact]
    public void AContradictoryPuzzleHasNoSolution()
    {
        // The first row leaves only 9 for its last cell, but a 9 already sits below it.
        var puzzle = "12345678." + new string('.', 8) + "." + new string('.', 63);
        var cells = SudokuSolver.Parse(puzzle[..9] + "........9" + new string('.', 63));

        var outcome = SudokuSolver.Solve(cells);

        Assert.Null(outcome.Solution);
        Assert.False(outcome.Unique);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("x")]
    public void MalformedTextIsRejected(string text) => Assert.Throws<FormatException>(() => SudokuSolver.Parse(text));

    [Fact]
    public void ClashingCluesAreRejected() =>
        Assert.Throws<FormatException>(() => SudokuSolver.Parse("11" + new string('.', 79)));

    [Theory]
    [InlineData('0')]
    [InlineData('_')]
    [InlineData('?')]
    public void SeveralEmptyMarksAreAccepted(char mark) =>
        Assert.All(SudokuSolver.Parse(new string(mark, 81)), cell => Assert.Equal(0, cell));
}
