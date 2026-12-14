using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class MandelbrotTests
{
    private static string[] Draw(int width = 41, int height = 21, double real = -0.5, double imaginary = 0, double zoom = 1, int iterations = 100) =>
        Mandelbrot.Render(width, height, real, imaginary, zoom, iterations).Split('\n');

    [Fact]
    public void TheCentreOfTheMainBodyIsInTheSet() =>
        Assert.Equal('@', Draw(real: -0.25, imaginary: 0, zoom: 8)[10][20]);

    [Fact]
    public void PointsFarFromTheSetEscapeAtOnce()
    {
        // At zoom 1 the view reaches real part 1.25 on the right: outside the set, so lightly shaded.
        var rows = Draw(width: 61, height: 21);

        Assert.All(rows, row => Assert.DoesNotContain('@', row[^Math.Min(5, row.Length)..]));
    }

    [Fact]
    public void ThePictureIsSymmetricAboveAndBelowTheRealAxis()
    {
        var rows = Draw(height: 21);

        Assert.Equal(rows.Reverse(), rows);
    }

    [Fact]
    public void SizeIsHonouredAndNoLineEndsInASpace()
    {
        var rows = Draw(width: 30, height: 12);

        Assert.Equal(12, rows.Length);
        Assert.All(rows, row => Assert.True(row.Length <= 30));
        Assert.All(rows, row => Assert.Equal(row.TrimEnd(), row));
    }

    [Fact]
    public void ZoomingInOnTheSetFillsTheViewWithTheDarkestShade() =>
        Assert.All(Draw(real: -0.1, imaginary: 0, zoom: 100), row => Assert.All(row, c => Assert.Equal('@', c)));

    [Fact]
    public void MoreIterationsNeverMakeAPointEscapeSooner()
    {
        var few = string.Concat(Draw(iterations: 10));
        var many = string.Concat(Draw(iterations: 500));

        Assert.True(many.Count(c => c == '@') <= few.Count(c => c == '@'));
    }

    [Fact]
    public void ItIsDeterministic() => Assert.Equal(Draw(), Draw());

    [Theory]
    [InlineData(3, 10, 0, 0, 1, 10)]
    [InlineData(301, 10, 0, 0, 1, 10)]
    [InlineData(10, 3, 0, 0, 1, 10)]
    [InlineData(10, 301, 0, 0, 1, 10)]
    [InlineData(10, 10, double.NaN, 0, 1, 10)]
    [InlineData(10, 10, 0, double.PositiveInfinity, 1, 10)]
    [InlineData(10, 10, 0, 0, 0, 10)]
    [InlineData(10, 10, 0, 0, -1, 10)]
    [InlineData(10, 10, 0, 0, double.NaN, 10)]
    [InlineData(10, 10, 0, 0, 1, 0)]
    [InlineData(10, 10, 0, 0, 1, 10001)]
    public void BadArgumentsAreRefused(int width, int height, double real, double imaginary, double zoom, int iterations) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Mandelbrot.Render(width, height, real, imaginary, zoom, iterations));
}
