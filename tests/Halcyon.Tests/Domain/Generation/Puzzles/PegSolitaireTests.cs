using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class PegSolitaireTests
{
    [Theory]
    [InlineData((int)PegBoardKind.English, 33)]
    [InlineData((int)PegBoardKind.Triangle, 15)]
    public void BoardsHaveTheirHoles(int kind, int size) => Assert.Equal(size, PegSolitaire.Create((PegBoardKind)kind).Size);

    [Fact]
    public void TheEnglishBoardStartsWithTheCentreEmpty()
    {
        var board = PegSolitaire.Create(PegBoardKind.English);
        Assert.Equal(
            ["    o o o", "    o o o", "o o o o o o o", "o o o . o o o", "o o o o o o o", "    o o o", "    o o o"],
            board.Render(board.Start(board.DefaultHole())));
    }

    [Fact]
    public void TheCentreStartSolvesInThirtyOneJumpsAndEndsWithOnePeg()
    {
        var board = PegSolitaire.Create(PegBoardKind.English);
        var pegs = board.Start(board.DefaultHole());
        var jumps = board.Solve(pegs)!;

        Assert.Equal(31, jumps.Count);
        foreach (var jump in jumps)
        {
            Assert.Contains(jump, board.Moves(pegs));
            pegs = PegSolitaire.Apply(pegs, jump);
        }

        Assert.Equal(1, PegSolitaire.Count(pegs));
    }

    [Fact]
    public void TheTriangleSolvesInThirteenJumps()
    {
        var board = PegSolitaire.Create(PegBoardKind.Triangle);
        Assert.Equal(13, board.Solve(board.Start(0))!.Count);
    }

    [Fact]
    public void ABoardWithOnePegIsAlreadySolved()
    {
        var board = PegSolitaire.Create(PegBoardKind.Triangle);
        Assert.Empty(board.Solve(1UL)!);
    }

    [Fact]
    public void ADeadPositionHasNoSolution()
    {
        var board = PegSolitaire.Create(PegBoardKind.Triangle);
        Assert.Null(board.Solve(1UL | 1UL << 14));
    }

    [Fact]
    public void ApplyRemovesTheJumpedPeg()
    {
        var board = PegSolitaire.Create(PegBoardKind.Triangle);
        var jump = board.Moves(board.Start(0)).First();
        var after = PegSolitaire.Apply(board.Start(0), jump);

        Assert.Equal(13, PegSolitaire.Count(after));
        Assert.Equal(0, (int)(after >> jump.From & 1));
        Assert.Equal(0, (int)(after >> jump.Over & 1));
        Assert.Equal(1, (int)(after >> jump.To & 1));
    }

    [Theory]
    [InlineData("D4", true)]
    [InlineData("d4", true)]
    [InlineData("C1", true)]
    [InlineData("A1", false)]
    [InlineData("A", false)]
    [InlineData("D4x", false)]
    [InlineData("H1", false)]
    public void NamesFindCells(string name, bool exists) => Assert.Equal(exists, PegSolitaire.Create(PegBoardKind.English).Find(name) >= 0);

    [Fact]
    public void NamesRoundTrip()
    {
        var board = PegSolitaire.Create(PegBoardKind.English);
        Assert.Equal(board.DefaultHole(), board.Find(board.Name(board.DefaultHole())));
        Assert.Equal("D4", board.Name(board.DefaultHole()));
    }

    [Fact]
    public void StartRefusesAnUnknownHole() => Assert.Throws<ArgumentOutOfRangeException>(() => PegSolitaire.Create(PegBoardKind.Triangle).Start(15));
}
