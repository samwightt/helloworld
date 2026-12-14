using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class NormalityTestTests
{
    private static double[] Gaussian(int n, int seed)
    {
        var random = new Random(seed);
        return [.. Enumerable.Range(0, n).Select(_ => Distributions.Normal(random))];
    }

    [Fact]
    public void NormalDataPasses()
    {
        var r = NormalityTest.Jarque(Gaussian(500, 1));

        Assert.True(r.PValue > 0.05);
        Assert.InRange(r.Skewness, -0.3, 0.3);
        Assert.InRange(r.ExcessKurtosis, -0.5, 0.5);
    }

    [Fact]
    public void SkewedDataFails()
    {
        var r = NormalityTest.Jarque([.. Gaussian(300, 2).Select(Math.Exp)]);

        Assert.True(r.PValue < 0.001);
        Assert.True(r.Skewness > 1);
    }

    [Fact]
    public void UniformDataHasLightTails()
    {
        var r = NormalityTest.Jarque([.. Enumerable.Range(0, 400).Select(i => i / 400.0)]);

        Assert.InRange(r.ExcessKurtosis, -1.3, -1.1);
        Assert.True(r.PValue < 0.05);
    }

    [Fact]
    public void ASymmetricSampleHasNoSkew() => Assert.Equal(0, NormalityTest.Jarque([-3, -2, -1, 0, 0, 1, 2, 3]).Skewness, 9);

    [Fact]
    public void BadInputsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => NormalityTest.Jarque([1, 2, 3]));
        Assert.Throws<ArgumentException>(() => NormalityTest.Jarque([.. Enumerable.Repeat(2.0, 10)]));
    }
}
