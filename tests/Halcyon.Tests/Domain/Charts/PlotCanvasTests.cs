using Halcyon.Domain.Charts;

namespace Halcyon.Tests.Domain.Charts;

public class PlotCanvasTests
{
    private static PlotCanvas Make() => new(11, 11, -5, 5, -5, 5);

    [Fact]
    public void ColumnsAndRowsMapTheRectangle()
    {
        var canvas = Make();

        Assert.Equal(0, canvas.ColumnOf(-5));
        Assert.Equal(10, canvas.ColumnOf(5));
        Assert.Equal(5, canvas.ColumnOf(0));
        Assert.Equal(0, canvas.RowOf(5));
        Assert.Equal(10, canvas.RowOf(-5));
        Assert.Null(canvas.ColumnOf(6));
        Assert.Null(canvas.RowOf(-6));
    }

    [Fact]
    public void AxesCrossAsAPlus()
    {
        var canvas = Make();
        canvas.DrawAxes();
        var lines = canvas.Lines();

        Assert.Equal('+', lines[5][5]);
        Assert.Equal('|', lines[0][5]);
        Assert.Equal("-----------", lines[5].Replace('+', '-'));
    }

    [Fact]
    public void NoAxesAreDrawnWhenZeroIsOffTheCanvas()
    {
        var canvas = new PlotCanvas(10, 10, 1, 5, 1, 5);
        canvas.DrawAxes();

        Assert.All(canvas.Lines(), line => Assert.Equal(string.Empty, line));
    }

    [Fact]
    public void PutMarksPointsAndIgnoresThoseOffTheCanvas()
    {
        var canvas = Make();
        canvas.Put(0, 0, 'x');
        canvas.Put(99, 0, 'y');
        canvas.PutInColumn(1, 5, 'z');

        Assert.Equal('x', canvas.Lines()[5][5]);
        Assert.Equal('z', canvas.Lines()[0][1]);
        Assert.DoesNotContain('y', string.Concat(canvas.Lines()));
        Assert.Equal((11, 11), (canvas.Width, canvas.Height));
    }

    [Fact]
    public void FittingPlacesTheExtremesAtTheCorners()
    {
        var canvas = PlotCanvas.Fitting([(0, 0), (10, 5)], 11, 6);

        Assert.Equal(0, canvas.ColumnOf(0));
        Assert.Equal(10, canvas.ColumnOf(10));
        Assert.Equal(0, canvas.RowOf(5));
    }

    [Fact]
    public void FittingGivesASinglePointRoomToSit()
    {
        var canvas = PlotCanvas.Fitting([(3, 3)], 11, 11);

        Assert.NotNull(canvas.ColumnOf(3));
        Assert.NotNull(canvas.RowOf(3));
    }
}
