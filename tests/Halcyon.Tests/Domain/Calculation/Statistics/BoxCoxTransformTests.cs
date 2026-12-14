using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class BoxCoxTransformTests
{
    private static double[] LogNormal(int n, int seed)
    {
        var random = new Random(seed);
        return [.. Enumerable.Range(0, n).Select(_ => Math.Exp(1 + (0.6 * Distributions.Normal(random))))];
    }

    [Fact]
    public void LogNormalDataNeedsAboutALog()
    {
        var transform = BoxCoxTransform.Fit(LogNormal(500, 1));

        Assert.InRange(transform.Lambda, -0.3, 0.3);
        Assert.Contains("logarithm", transform.Describe());
    }

    [Fact]
    public void SquaredNormalDataNeedsAboutASquareRoot()
    {
        var random = new Random(2);
        var data = Enumerable.Range(0, 600).Select(_ => Math.Pow(10 + Distributions.Normal(random), 2)).ToArray();

        Assert.InRange(BoxCoxTransform.Fit(data).Lambda, 0.35, 0.65);
    }

    [Fact]
    public void TheTransformReducesSkewness()
    {
        var data = LogNormal(400, 3);
        var after = BoxCoxTransform.Fit(data).Transform(data);

        Assert.True(Math.Abs(NormalityTest.Jarque(after).Skewness) < Math.Abs(NormalityTest.Jarque(data).Skewness) / 3);
    }

    [Fact]
    public void LambdaZeroIsTheLogAndOneIsAShift()
    {
        Assert.Equal(Math.Log(5), BoxCoxTransform.With(0).Transform([5])[0], 12);
        Assert.Equal(4, BoxCoxTransform.With(1).Transform([5])[0], 12);
        Assert.Equal((Math.Sqrt(9) - 1) / 0.5, BoxCoxTransform.With(0.5).Transform([9])[0], 12);
    }

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => BoxCoxTransform.Fit([1, 2]));
        Assert.Throws<ArgumentException>(() => BoxCoxTransform.Fit([1, 2, 0]));
        Assert.Throws<ArgumentException>(() => BoxCoxTransform.Fit([2, 2, 2]));
        Assert.Throws<ArgumentException>(() => BoxCoxTransform.With(1).Transform([1, -1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => BoxCoxTransform.With(9));
        Assert.Throws<ArgumentOutOfRangeException>(() => BoxCoxTransform.With(double.NaN));
    }
}
