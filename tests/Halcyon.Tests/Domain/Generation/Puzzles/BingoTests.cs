using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Tests.Domain.Generation.Puzzles;

public class BingoTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void EveryColumnHoldsFiveDifferentNumbersFromItsOwnRange(int seed)
    {
        var card = Bingo.Card(new Random(seed));

        for (var column = 0; column < 5; column++)
        {
            var numbers = Enumerable.Range(0, 5).Select(row => card[row, column]).Where(number => number != 0).ToList();
            Assert.Equal(column == 2 ? 4 : 5, numbers.Count);
            Assert.Equal(numbers.Count, numbers.Distinct().Count());
            Assert.All(numbers, number => Assert.InRange(number, (15 * column) + 1, (15 * column) + 15));
        }
    }

    [Fact]
    public void TheCentreIsFree() => Assert.Equal(0, Bingo.Card(new Random(1))[2, 2]);

    [Fact]
    public void TheSameSeedMakesTheSameCard() =>
        Assert.Equal(Bingo.Render(Bingo.Card(new Random(5))), Bingo.Render(Bingo.Card(new Random(5))));

    [Fact]
    public void ACardIsDrawnWithItsHeaderAndFreeSquare()
    {
        var lines = Bingo.Render(Bingo.Card(new Random(1))).Split('\n');

        Assert.Equal(6, lines.Length);
        Assert.Equal("   B    I    N    G    O", lines[0]);
        Assert.Contains("FREE", lines[3]);
    }

    [Fact]
    public void TheCallsCoverEveryBallOnceWithTheRightLetters()
    {
        var calls = Bingo.Calls(new Random(3));

        Assert.Equal(75, calls.Count);
        Assert.Equal(75, calls.Distinct().Count());
        Assert.All(calls, call => Assert.Equal(Bingo.Letters[(int.Parse(call[1..]) - 1) / 15], call[0]));
    }

    [Fact]
    public void NullRandomsAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Bingo.Card(null!));
        Assert.Throws<ArgumentNullException>(() => Bingo.Calls(null!));
    }
}
