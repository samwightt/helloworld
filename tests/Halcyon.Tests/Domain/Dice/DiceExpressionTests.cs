using Halcyon.Domain.Dice;

namespace Halcyon.Tests.Domain.Dice;

public class DiceExpressionTests
{
    /// <summary>A "random" source that hands out the given die faces in order.</summary>
    private sealed class Faces(params int[] faces) : Random
    {
        private int _next;

        public override int Next(int minValue, int maxValue) => faces[_next++];
    }

    private static DiceRoll Roll(string expression, params int[] faces) => DiceExpression.Parse(expression).Roll(new Faces(faces));

    [Fact]
    public void ItAddsDiceAndNumbers()
    {
        var roll = Roll("2d6+3", 4, 5);

        Assert.Equal(12, roll.Total);
        Assert.Equal("[4, 5] + 3", roll.Detail);
    }

    [Fact]
    public void ItSubtractsAndAcceptsSeveralGroups()
    {
        var roll = Roll("1d8 + 1d4 - 2", 6, 3);

        Assert.Equal(7, roll.Total);
        Assert.Equal("[6] + [3] - 2", roll.Detail);
    }

    [Fact]
    public void ALoneNumberAndALeadingSignAreExpressions()
    {
        Assert.Equal(7, Roll("7").Total);
        Assert.Equal(-2, Roll("-2").Total);
        Assert.Equal("-[3]", Roll("-d6", 3).Detail);
        Assert.Equal(3, Roll("+d6", 3).Total);
    }

    [Fact]
    public void DefaultsToOneDieAndIgnoresSpacesAndCase() => Assert.Equal(5, Roll(" D 6 ", 5).Total);

    [Fact]
    public void KeepHighestDropsTheLowestAndMarksThem()
    {
        var roll = Roll("4d6k3", 4, 3, 1, 6);

        Assert.Equal(13, roll.Total);
        Assert.Equal("[4, 3, ~1, 6]", roll.Detail);
    }

    [Fact]
    public void KeepLowestDropsTheHighest()
    {
        var roll = Roll("2d20kl1", 9, 17);

        Assert.Equal(9, roll.Total);
        Assert.Equal("[9, ~17]", roll.Detail);
    }

    [Fact]
    public void TiesKeepTheEarlierDie() => Assert.Equal("[5, ~5]", Roll("2d6k1", 5, 5).Detail);

    [Fact]
    public void ThePercentileDieHasAHundredSides()
    {
        var sides = new List<int>();
        DiceExpression.Parse("d%").Roll(new Capture(sides));

        Assert.Equal([101], sides);
    }

    private sealed class Capture(List<int> maximums) : Random
    {
        public override int Next(int minValue, int maxValue)
        {
            maximums.Add(maxValue);
            return 1;
        }
    }

    [Fact]
    public void TextIsTheCompactLowerCaseExpression() => Assert.Equal("2d6+3", DiceExpression.Parse(" 2D6 + 3 ").Text);

    [Fact]
    public void RealRandomnessStaysInRange()
    {
        var random = new Random(1);
        var expression = DiceExpression.Parse("3d6+2");

        Assert.All(Enumerable.Range(0, 200), _ => Assert.InRange(expression.Roll(random).Total, 5, 20));
    }

    [Theory]
    [InlineData("", "is empty")]
    [InlineData("  ", "is empty")]
    [InlineData("d", "after 'd' at position 2")]
    [InlineData("2d", "after 'd' at position 3")]
    [InlineData("+", "at position 2")]
    [InlineData("2d6+", "at position 5")]
    [InlineData("2d6x", "Unexpected 'x' at position 4")]
    [InlineData("0d6", "between 1 and 100 dice")]
    [InlineData("101d6", "between 1 and 100 dice")]
    [InlineData("1d1", "between 2 and 1000 sides")]
    [InlineData("1d1001", "between 2 and 1000 sides")]
    [InlineData("4d6k", "how many dice to keep")]
    [InlineData("4d6k0", "between 1 and 4 dice, not 0")]
    [InlineData("4d6k5", "between 1 and 4 dice, not 5")]
    [InlineData("2000000", "too large")]
    [InlineData("99999999999d6", "too large")]
    public void BadExpressionsAreRefused(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => DiceExpression.Parse(text)).Message);

    [Fact]
    public void TooManyTermsAreRefused() =>
        Assert.Contains("at most 20 terms", Assert.Throws<FormatException>(() => DiceExpression.Parse(string.Join("+", Enumerable.Repeat("1", 21)))).Message);

    [Fact]
    public void NullsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => DiceExpression.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => DiceExpression.Parse("d6").Roll(null!));
    }
}
