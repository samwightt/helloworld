using Halcyon.Domain.Text.Grids;

namespace Halcyon.Tests.Domain.Text.Grids;

public class TextGridTests
{
    private const string Block = "abc\ndef\n";

    [Fact]
    public void NoTurnNoFlipKeepsTheBlock() => Assert.Equal(["abc", "def"], TextGrid.Transform(Block, 0, false, false));

    [Fact]
    public void AQuarterTurnGoesClockwise() => Assert.Equal(["da", "eb", "fc"], TextGrid.Transform(Block, 1, false, false));

    [Fact]
    public void AHalfTurnReversesEverything() => Assert.Equal(["fed", "cba"], TextGrid.Transform(Block, 2, false, false));

    [Fact]
    public void AThreeQuarterTurnGoesAnticlockwise() => Assert.Equal(["cf", "be", "ad"], TextGrid.Transform(Block, 3, false, false));

    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 1)]
    [InlineData(-1, 3)]
    public void TurnsWrapAroundEveryFour(int turns, int equivalent) =>
        Assert.Equal(TextGrid.Transform(Block, equivalent, false, false), TextGrid.Transform(Block, turns, false, false));

    [Fact]
    public void ItFlipsHorizontally() => Assert.Equal(["cba", "fed"], TextGrid.Transform(Block, 0, true, false));

    [Fact]
    public void ItFlipsVertically() => Assert.Equal(["def", "abc"], TextGrid.Transform(Block, 0, false, true));

    [Fact]
    public void FlippingBothWaysEqualsAHalfTurn() =>
        Assert.Equal(TextGrid.Transform(Block, 2, false, false), TextGrid.Transform(Block, 0, true, true));

    [Fact]
    public void ARaggedBlockTurnsAsIfPadded() => Assert.Equal(["ca", " b"], TextGrid.Transform("ab\nc", 1, false, false));

    [Fact]
    public void AccentedLettersStayWhole() => Assert.Equal(["e\u0301", "b"], TextGrid.Transform("e\u0301b", 1, false, false));

    [Fact]
    public void EmptyTextGivesNoLines() => Assert.Empty(TextGrid.Transform("", 1, false, false));
}
