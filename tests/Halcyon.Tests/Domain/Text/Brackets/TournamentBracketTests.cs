using Halcyon.Domain.Text.Brackets;

namespace Halcyon.Tests.Domain.Text.Brackets;

public class TournamentBracketTests
{
    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "1 2")]
    [InlineData(4, "1 4 2 3")]
    [InlineData(8, "1 8 4 5 2 7 3 6")]
    public void SeedOrder_KeepsTopSeedsApartUntilLate(int size, string expected) =>
        Assert.Equal(expected, string.Join(' ', TournamentBracket.SeedOrder(size)));

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void SeedOrder_RejectsSizesThatAreNotPowersOfTwo(int size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TournamentBracket.SeedOrder(size));

    [Fact]
    public void Render_DrawsTwoEntrantsAsOneMatch() =>
        Assert.Equal(["A ──┐", "    ├───", "B ──┘"], TournamentBracket.Render(["A", "B"]));

    [Fact]
    public void Render_DrawsFourEntrantsInTwoRounds() =>
        Assert.Equal(
            [
                "A ──┐",
                "    ├───┐",
                "D ──┘   │",
                "        ├───",
                "B ──┐   │",
                "    ├───┘",
                "C ──┘",
            ],
            TournamentBracket.Render(["A", "B", "C", "D"]));

    [Fact]
    public void Render_GivesTheTopSeedsByesWhenThereAreNotEnoughEntrants()
    {
        var rows = TournamentBracket.Render(["A", "B", "C"]);

        Assert.Contains(rows, row => row.StartsWith("(bye) "));
        Assert.Equal(1, rows.Count(row => row.Contains("(bye)")));
        Assert.Equal(7, rows.Count);
    }

    [Fact]
    public void Render_PadsLabelsToTheWidestOne() =>
        Assert.Equal(["Alice ──┐", "        ├───", "Bo    ──┘"], TournamentBracket.Render(["Alice", "Bo"]));

    [Theory]
    [InlineData(1)]
    [InlineData(65)]
    public void Render_RejectsTooFewOrTooManyEntrants(int count) =>
        Assert.Throws<ArgumentException>(() => TournamentBracket.Render(Enumerable.Range(0, count).Select(n => $"p{n}").ToArray()));

    [Fact]
    public void Render_RejectsMissingEntrants() => Assert.Throws<ArgumentNullException>(() => TournamentBracket.Render(null!));

    [Fact]
    public void Render_HasNoTrailingSpaces() =>
        Assert.All(TournamentBracket.Render(["x", "yy", "zzz", "w", "v"]), row => Assert.Equal(row.TrimEnd(), row));
}
