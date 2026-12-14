using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class LangtonAntTests
{
    [Fact]
    public void TheFirstFourStepsWalkASquareBackToTheStart()
    {
        var ant = LangtonAnt.Create("RL", 11, 11);
        var (row, column) = (ant.Row, ant.Column);
        ant.Run(1);
        Assert.Equal((row, column + 1), (ant.Row, ant.Column));
        ant.Run(1);
        Assert.Equal((row + 1, column + 1), (ant.Row, ant.Column));
        ant.Run(2);

        Assert.Equal((row, column), (ant.Row, ant.Column));
        Assert.Equal([117, 4], ant.ColourCounts());
        Assert.Equal(4, ant.Steps);
    }

    [Fact]
    public void ColourCountsAlwaysCoverTheWholeGrid()
    {
        var ant = LangtonAnt.Create("LLRR", 20, 15);
        ant.Run(500);

        Assert.Equal(300, ant.ColourCounts().Sum());
    }

    [Fact]
    public void GoingStraightWrapsRoundTheGrid()
    {
        var ant = LangtonAnt.Create("N", 8, 6);
        ant.Run(6);

        Assert.Equal((3, 4), (ant.Row, ant.Column));
        Assert.Equal([48], ant.ColourCounts());
    }

    [Fact]
    public void ATurnAroundRuleOscillates()
    {
        var ant = LangtonAnt.Create("U", 9, 9);
        ant.Run(1);
        ant.Run(1);

        Assert.Equal((4, 4), (ant.Row, ant.Column));
    }

    [Fact]
    public void RunsAreResumable()
    {
        var whole = LangtonAnt.Create("RLR", 30, 20);
        whole.Run(1000);
        var parts = LangtonAnt.Create("RLR", 30, 20);
        parts.Run(400);
        parts.Run(600);

        Assert.Equal(whole.Render(" .#"), parts.Render(" .#"));
    }

    [Fact]
    public void RenderMarksTheAntAndUsesOneGlyphPerColour()
    {
        var ant = LangtonAnt.Create("RL", 9, 5);
        ant.Run(3);
        var picture = string.Join('\n', ant.Render(" #"));

        Assert.Single(picture, '@');
        Assert.Equal(5, ant.Render(" #").Count);
        Assert.Contains('#', picture);
    }

    [Fact]
    public void RulesAreCaseInsensitiveButMustBeValid()
    {
        Assert.Equal(2, LangtonAnt.Create("rl", 9, 9).ColourCounts().Length);
        Assert.Throws<ArgumentException>(() => LangtonAnt.Create("", 9, 9));
        Assert.Throws<ArgumentException>(() => LangtonAnt.Create("RX", 9, 9));
        Assert.Throws<ArgumentException>(() => LangtonAnt.Create(new string('R', 13), 9, 9));
        Assert.Throws<ArgumentException>(() => LangtonAnt.Create("RL", 9, 9).Render(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => LangtonAnt.Create("RL", 4, 9));
        Assert.Throws<ArgumentOutOfRangeException>(() => LangtonAnt.Create("RL", 9, 201));
        Assert.Throws<ArgumentOutOfRangeException>(() => LangtonAnt.Create("RL", 9, 9).Run(-1));
    }
}
