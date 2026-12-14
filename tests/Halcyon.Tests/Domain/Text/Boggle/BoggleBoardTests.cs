using Halcyon.Domain.Text.Boggle;

namespace Halcyon.Tests.Domain.Text.Boggle;

public class BoggleBoardTests
{
    private static readonly BoggleBoard Board = BoggleBoard.Parse("cat dog sun");

    [Fact]
    public void Parse_ReadsASquareOfLettersIgnoringWhitespaceAndCase()
    {
        var board = BoggleBoard.Parse("A b\nC D");

        Assert.Equal(2, board.Size);
        Assert.Equal(["A B", "C D"], board.Render());
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("a")]
    [InlineData("ab1d")]
    [InlineData("")]
    public void Parse_RejectsBadBoards(string letters) => Assert.Throws<FormatException>(() => BoggleBoard.Parse(letters));

    [Fact]
    public void Parse_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => BoggleBoard.Parse(null!));

    [Fact]
    public void Solve_FindsWordsByWalkingBetweenNeighbours() =>
        Assert.Equal(["cat", "dog", "tag"], Board.Solve(["cat", "dog", "cow", "tag"], 3));

    [Fact]
    public void Solve_AllowsDiagonalsButNotReusingACell()
    {
        var board = BoggleBoard.Parse("cat dog sun");

        Assert.Contains("cod", board.Solve(["cod"], 3));
        Assert.Empty(board.Solve(["tat", "sus"], 3));
    }

    [Fact]
    public void Solve_OrdersLongestFirstThenAlphabetically() =>
        Assert.Equal(["cats", "cat", "cod"], BoggleBoard.Parse("catsdogxxxxxxxxx").Solve(["cod", "cat", "cats"], 3));

    [Fact]
    public void Solve_IgnoresCaseShortWordsAndNonWords() =>
        Assert.Equal(["cat"], Board.Solve(["CAT", "at", "c4t", "ca-t"], 3));

    [Fact]
    public void Solve_ReportsEachWordOnceEvenWithManyPaths() =>
        Assert.Single(BoggleBoard.Parse("aa aa").Solve(["aa", "aa"], 2));

    [Fact]
    public void Solve_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Board.Solve(null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Board.Solve([], 0));
    }

    [Fact]
    public void Random_IsRepeatableAndDrawsFromTheWordLetters()
    {
        var first = BoggleBoard.Random(4, ["abc"], new Random(1));

        Assert.Equal(first.Render(), BoggleBoard.Random(4, ["abc"], new Random(1)).Render());
        Assert.All(first.Render().SelectMany(row => row.Split(' ')), letter => Assert.Contains(letter, new[] { "A", "B", "C" }));
        Assert.Equal(4, first.Size);
    }

    [Fact]
    public void Random_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => BoggleBoard.Random(4, null!, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => BoggleBoard.Random(4, ["a"], null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => BoggleBoard.Random(1, ["a"], new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => BoggleBoard.Random(9, ["a"], new Random(1)));
        Assert.Throws<InvalidOperationException>(() => BoggleBoard.Random(4, ["123"], new Random(1)));
    }
}
