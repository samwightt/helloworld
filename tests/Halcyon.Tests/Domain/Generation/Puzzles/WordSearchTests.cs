using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class WordSearchTests
{
    private static string[] Rows(WordSearch puzzle, bool answers = false) =>
        puzzle.Render(answers).Split('\n').Select(line => line.Replace(" ", "")).ToArray();

    private static bool Reads(string[] grid, string word)
    {
        var size = grid.Length;
        (int, int)[] directions = [(0, 1), (1, 0), (1, 1), (-1, 1), (0, -1), (-1, 0), (-1, -1), (1, -1)];
        for (var r = 0; r < size; r++)
        {
            for (var c = 0; c < size; c++)
            {
                foreach (var (dr, dc) in directions)
                {
                    var index = 0;
                    while (index < word.Length && r + (dr * index) >= 0 && r + (dr * index) < size && c + (dc * index) >= 0 && c + (dc * index) < size
                        && grid[r + (dr * index)][c + (dc * index)] == word[index])
                    {
                        index++;
                    }

                    if (index == word.Length)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void EveryWordCanBeReadInTheGrid(int seed)
    {
        var puzzle = WordSearch.Create(["cat", "Dog", "bird", "elephant"], 12, new Random(seed));
        var grid = Rows(puzzle);

        Assert.Equal(12, puzzle.Size);
        Assert.All(grid, row => Assert.Equal(12, row.Length));
        Assert.All(puzzle.Words, word => Assert.True(Reads(grid, word), word));
        Assert.Equal(["CAT", "DOG", "BIRD", "ELEPHANT"], puzzle.Words);
    }

    [Fact]
    public void TheGridIsUpperCaseLetters() =>
        Assert.All(Rows(WordSearch.Create(["a"], 5, new Random(1))), row => Assert.All(row, c => Assert.InRange(c, 'A', 'Z')));

    [Fact]
    public void TheSameSeedMakesTheSamePuzzle() =>
        Assert.Equal(WordSearch.Create(["one", "two"], 9, new Random(4)).Render(false), WordSearch.Create(["one", "two"], 9, new Random(4)).Render(false));

    [Fact]
    public void TheAnswerKeyShowsOnlyHiddenLetters()
    {
        var puzzle = WordSearch.Create(["cat"], 6, new Random(2));
        var key = string.Concat(Rows(puzzle, true));

        Assert.Equal(3, key.Count(c => c != '.'));
        Assert.Equal("ACT", string.Concat(key.Where(c => c != '.').Order()));
    }

    [Fact]
    public void WordsMayShareLetters() =>
        Assert.True(Reads(Rows(WordSearch.Create(["aaaa", "aaaa", "aaaa"], 4, new Random(1))), "AAAA"));

    [Fact]
    public void ACrowdedGridIsReported() =>
        Assert.Throws<InvalidOperationException>(() => WordSearch.Create(Enumerable.Range(0, 30).Select(n => (char)('a' + (n % 26)) + "bcdefg").ToArray(), 7, new Random(1)));

    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    [InlineData("café")]
    [InlineData("toolongword")]
    public void BadWordsAreRefused(string word) => Assert.Throws<ArgumentException>(() => WordSearch.Create([word], 5, new Random(1)));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => WordSearch.Create([], 5, new Random(1)));
        Assert.Throws<ArgumentException>(() => WordSearch.Create(Enumerable.Repeat("a", 51).ToArray(), 5, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => WordSearch.Create(["a"], 2, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => WordSearch.Create(["a"], 41, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => WordSearch.Create(null!, 5, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => WordSearch.Create(["a"], 5, null!));
    }
}
