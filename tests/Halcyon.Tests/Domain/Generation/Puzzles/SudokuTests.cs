using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class SudokuTests
{
    private static bool IsValidSolution(IReadOnlyList<int> grid)
    {
        var groups = new List<IEnumerable<int>>();
        for (var i = 0; i < 9; i++)
        {
            groups.Add(Enumerable.Range(0, 9).Select(j => grid[(i * 9) + j]).ToList());
            groups.Add(Enumerable.Range(0, 9).Select(j => grid[(j * 9) + i]).ToList());
            groups.Add(Enumerable.Range(0, 9).Select(j => grid[(((i / 3 * 3) + (j / 3)) * 9) + ((i % 3 * 3) + (j % 3))]).ToList());
        }

        return groups.All(group => group.Order().SequenceEqual(Enumerable.Range(1, 9)));
    }

    [Theory]
    [InlineData(1, 30)]
    [InlineData(2, 40)]
    [InlineData(3, 25)]
    public void ThePuzzleHasOneSolutionWhichTheSolutionGives(int seed, int clues)
    {
        var sudoku = Sudoku.Create(clues, new Random(seed));

        Assert.True(IsValidSolution(sudoku.Solution));
        Assert.InRange(sudoku.Clues, clues, 81);
        Assert.All(Enumerable.Range(0, 81).Where(i => sudoku.Puzzle[i] != 0), i => Assert.Equal(sudoku.Solution[i], sudoku.Puzzle[i]));
        Assert.Equal(1, Sudoku.CountSolutions(sudoku.Puzzle.ToArray(), 2));
    }

    [Fact]
    public void ItKeepsTheRequestedCluesWhenPossible() => Assert.Equal(40, Sudoku.Create(40, new Random(5)).Clues);

    [Fact]
    public void AllCluesLeavesTheSolutionIntact()
    {
        var sudoku = Sudoku.Create(81, new Random(1));

        Assert.Equal(sudoku.Solution, sudoku.Puzzle);
    }

    [Fact]
    public void TheSameSeedMakesTheSamePuzzle() =>
        Assert.Equal(Sudoku.Create(35, new Random(9)).Puzzle, Sudoku.Create(35, new Random(9)).Puzzle);

    [Fact]
    public void CountSolutions_RecognisesAmbiguousAndImpossibleGrids()
    {
        Assert.Equal(2, Sudoku.CountSolutions(new int[81], 2));
        var contradiction = new int[81];
        for (var column = 1; column < 9; column++)
        {
            contradiction[column] = column;
        }

        contradiction[9] = 9;
        Assert.Equal(0, Sudoku.CountSolutions(contradiction, 2));
    }

    [Fact]
    public void RenderDrawsBoxesAndDots()
    {
        var cells = Enumerable.Range(0, 81).Select(i => i % 9 == 0 ? 0 : (i % 9)).ToArray();
        var lines = Sudoku.Render(cells).Split('\n');

        Assert.Equal(11, lines.Length);
        Assert.Equal(". 1 2 | 3 4 5 | 6 7 8", lines[0]);
        Assert.Equal("------+-------+------", lines[3]);
        Assert.Equal("------+-------+------", lines[7]);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Sudoku.Create(30, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Sudoku.Create(21, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Sudoku.Create(82, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => Sudoku.Render(null!));
        Assert.Throws<ArgumentException>(() => Sudoku.Render(new int[80]));
        Assert.Throws<ArgumentException>(() => Sudoku.Render(Enumerable.Repeat(10, 81).ToArray()));
    }
}
