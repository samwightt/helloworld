using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class BifurcationDiagramTests
{
    [Theory]
    [InlineData(2.5, 1)]
    [InlineData(3.2, 2)]
    [InlineData(3.5, 4)]
    [InlineData(3.83, 3)]
    [InlineData(3.9, 0)]
    public void PeriodFindsTheCycleLength(double rate, int expected) => Assert.Equal(expected, BifurcationDiagram.Period(rate));

    [Fact]
    public void BelowOneThePopulationDiesOut() => Assert.Equal(1, BifurcationDiagram.Period(0.5));

    [Fact]
    public void ASteadyRateOccupiesTheSingleRowOfItsFixedPoint()
    {
        var diagram = BifurcationDiagram.Compute(2.5, 2.6, 8, 20, 500, 50);

        var rows = Enumerable.Range(0, 20).Where(row => diagram.Visits[row, 0] > 0).ToArray();

        Assert.InRange(rows.Length, 1, 2);
        Assert.All(rows, row => Assert.InRange(row, 7, 8));
    }

    [Fact]
    public void EachColumnRecordsEveryIteration()
    {
        var diagram = BifurcationDiagram.Compute(3, 4, 12, 10, 100, 77);

        for (var column = 0; column < 12; column++)
        {
            Assert.Equal(77, Enumerable.Range(0, 10).Sum(row => diagram.Visits[row, column]));
        }
    }

    [Fact]
    public void ChaosSpreadsOverManyRowsWhereOrderUsesFew()
    {
        var diagram = BifurcationDiagram.Compute(2.9, 3.95, 30, 20, 300, 300);

        int RowsUsed(int column) => Enumerable.Range(0, 20).Count(row => diagram.Visits[row, column] > 0);

        Assert.True(RowsUsed(29) > 10);
        Assert.True(RowsUsed(0) <= 2);
    }

    [Fact]
    public void RenderHasOneLinePerRowAndNoneWiderThanTheGrid()
    {
        var lines = BifurcationDiagram.Compute(2.5, 4, 40, 15, 200, 200).Render();

        Assert.Equal(15, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 40));
        Assert.Contains(lines, line => line.Contains('@'));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Compute(-1, 4, 20, 20, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Compute(2, 5, 20, 20, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Compute(3, 3, 20, 20, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Compute(2, 4, 3, 20, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Compute(2, 4, 20, 20, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Period(4.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => BifurcationDiagram.Period(2, 0));
    }
}
