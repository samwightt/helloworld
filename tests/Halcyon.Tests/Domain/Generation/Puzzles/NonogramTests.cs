using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class NonogramTests
{
    private static readonly string[] Picture = ["##.#", "....", "####", ".#.."];

    [Fact]
    public void RowClues_ListTheRunsOfEachRow() =>
        Assert.Equal(["2 1", "0", "4", "1"], Nonogram.FromPicture(Picture).RowClues().Select(clue => string.Join(' ', clue)));

    [Fact]
    public void ColumnClues_ListTheRunsOfEachColumn() =>
        Assert.Equal(["1 1", "1 2", "1", "1 1"], Nonogram.FromPicture(Picture).ColumnClues().Select(clue => string.Join(' ', clue)));

    [Fact]
    public void Render_ShowsCluesAndABlankGrid() =>
        Assert.Equal(
            "       1  1     1\n"
            + "       1  2  1  1\n"
            + "    +------------\n"
            + "2 1 | .  .  .  .\n"
            + "  0 | .  .  .  .\n"
            + "  4 | .  .  .  .\n"
            + "  1 | .  .  .  .",
            Nonogram.FromPicture(Picture).Render(false));

    [Fact]
    public void Render_WithTheSolutionFillsThePicture()
    {
        var rows = Nonogram.FromPicture(Picture).Render(true).Split('\n');

        Assert.Equal("2 1 | #  #  .  #", rows[^4]);
        Assert.Equal("  4 | #  #  #  #", rows[^2]);
    }

    [Fact]
    public void Random_IsRepeatableAndRespectsTheExtremes()
    {
        Assert.Equal(Nonogram.Random(8, 6, 0.5, new Random(2)).Render(true), Nonogram.Random(8, 6, 0.5, new Random(2)).Render(true));
        Assert.DoesNotContain('#', Nonogram.Random(5, 5, 0, new Random(1)).Render(true));
        Assert.Equal(25, Nonogram.Random(5, 5, 1, new Random(1)).Render(true).Count(c => c == '#'));
    }

    [Fact]
    public void Random_HasTheRequestedSize()
    {
        var puzzle = Nonogram.Random(7, 3, 0.5, new Random(1));

        Assert.Equal(7, puzzle.Width);
        Assert.Equal(3, puzzle.Height);
    }

    [Theory]
    [InlineData(1, 5, 0.5)]
    [InlineData(5, 31, 0.5)]
    [InlineData(5, 5, 1.5)]
    [InlineData(5, 5, double.NaN)]
    public void Random_RejectsBadArguments(int width, int height, double density) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Nonogram.Random(width, height, density, new Random(1)));

    [Fact]
    public void Random_RejectsMissingRandom() => Assert.Throws<ArgumentNullException>(() => Nonogram.Random(5, 5, 0.5, null!));

    [Fact]
    public void FromPicture_RejectsBadPictures()
    {
        Assert.Throws<ArgumentNullException>(() => Nonogram.FromPicture(null!));
        Assert.Throws<ArgumentException>(() => Nonogram.FromPicture(["##", "#"]));
        Assert.Throws<ArgumentException>(() => Nonogram.FromPicture(["##"]));
    }
}
