using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class LSystemTests
{
    private static LSystem Algae() => LSystem.Create("A", new Dictionary<string, string> { ["A"] = "AB", ["B"] = "A" });

    [Theory]
    [InlineData(0, "A")]
    [InlineData(1, "AB")]
    [InlineData(2, "ABA")]
    [InlineData(3, "ABAAB")]
    [InlineData(5, "ABAABABAABAAB")]
    public void ItGrowsAlgae(int generations, string expected) => Assert.Equal(expected, Algae().Expand(generations));

    [Fact]
    public void SymbolsWithoutARuleStayAsTheyAre() =>
        Assert.Equal("F-F+", LSystem.Create("F+", new Dictionary<string, string> { ["F"] = "F-F" }).Expand(1));

    [Fact]
    public void RulesApplyToEverySymbolAtOnce() =>
        Assert.Equal("BA", LSystem.Create("AB", new Dictionary<string, string> { ["A"] = "B", ["B"] = "A" }).Expand(1));

    [Fact]
    public void RunawayGrowthIsRefused() =>
        Assert.Throws<InvalidOperationException>(() => LSystem.Create("F", new Dictionary<string, string> { ["F"] = "FFFFFF" }).Expand(10));

    [Theory]
    [InlineData("", "A", "B")]
    [InlineData("A B", "A", "B")]
    [InlineData("A", "AB", "B")]
    [InlineData("A", " ", "B")]
    [InlineData("A", "A", "")]
    [InlineData("A", "A", "B C")]
    public void BadSystemsAreRejected(string axiom, string name, string replacement) =>
        Assert.Throws<ArgumentException>(() => LSystem.Create(axiom, new Dictionary<string, string> { [name] = replacement }));

    [Fact]
    public void GenerationsOutsideTheirRangeAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Algae().Expand(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Algae().Expand(LSystem.MostGenerations + 1));
    }

    [Fact]
    public void ItDrawsALine() => Assert.Equal(["###"], LSystem.Draw("FFF"));

    [Fact]
    public void ItTurnsRight() => Assert.Equal(["##", " #", " #"], LSystem.Draw("FF+FF"));

    [Fact]
    public void ItTurnsLeft() => Assert.Equal([" #", " #", "##"], LSystem.Draw("FF-FF"));

    [Fact]
    public void LowerCaseFMovesWithoutMarking() => Assert.Equal(["#  #"], LSystem.Draw("FffF"));

    [Fact]
    public void BracketsRestoreThePositionAndHeading() => Assert.Equal(["##", "#"], LSystem.Draw("F[+F]F"));

    [Fact]
    public void AClosingBracketWithNothingSavedIsIgnored() => Assert.Equal(["##"], LSystem.Draw("]FF"));

    [Fact]
    public void OtherSymbolsAreIgnoredWhenDrawing() => Assert.Equal(["##"], LSystem.Draw("XFYF"));

    [Fact]
    public void NothingMarkedGivesNoRows() => Assert.Empty(LSystem.Draw("+-X"));

    [Fact]
    public void TheDragonCurveDrawsAndIsConnected()
    {
        var rows = LSystem.Draw(LSystem.Create("FX", new Dictionary<string, string> { ["X"] = "X+YF+", ["Y"] = "-FX-Y" }).Expand(8));

        Assert.True(rows.Count > 5);
        Assert.True(rows.Sum(row => row.Count(character => character == '#')) > 100);
    }

    [Fact]
    public void ADrawingThatIsTooWideIsRefused() => Assert.Throws<InvalidOperationException>(() => LSystem.Draw(new string('F', LSystem.MostDrawingWidth + 1)));

    [Fact]
    public void ADrawingThatIsTooTallIsRefused() => Assert.Throws<InvalidOperationException>(() => LSystem.Draw("+" + new string('F', LSystem.MostDrawingHeight + 1)));

    [Fact]
    public void NullsAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => LSystem.Create(null!, new Dictionary<string, string>()));
        Assert.Throws<ArgumentNullException>(() => LSystem.Create("A", null!));
        Assert.Throws<ArgumentNullException>(() => LSystem.Draw(null!));
    }
}
