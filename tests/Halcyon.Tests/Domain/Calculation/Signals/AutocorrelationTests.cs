using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class AutocorrelationTests
{
    private static IReadOnlyList<double> Sine(int period, int samples, double noise = 0, int seed = 1) =>
        SignalSynthesizer.Synthesize([new Tone(1.0 / period, 1, 0)], Waveform.Sine, samples, 1, 0, noise, new Random(seed));

    [Fact]
    public void LagZeroIsPerfectCorrelation() => Assert.Equal(1, Autocorrelation.Of(Sine(10, 100), 5).Coefficients[0], 12);

    [Fact]
    public void ACoefficientNeverExceedsOneInSize() => Assert.All(Autocorrelation.Of(Sine(7, 140, 0.5), 60).Coefficients, r => Assert.InRange(r, -1.0001, 1.0001));

    [Theory]
    [InlineData(8)]
    [InlineData(20)]
    [InlineData(33)]
    public void ASineHasItsPeriodAsTheFirstPeak(int period) => Assert.Equal(period, Autocorrelation.Of(Sine(period, period * 8), period * 2).Period);

    [Fact]
    public void NoiseDoesNotHideThePeriod() => Assert.Equal(25, Autocorrelation.Of(Sine(25, 400, 0.6, 5), 60).Period);

    [Fact]
    public void ARampHasNoPeriod() => Assert.Null(Autocorrelation.Of([.. Enumerable.Range(0, 50).Select(i => (double)i)], 25).Period);

    [Fact]
    public void WhiteNoiseHasNoPeriod()
    {
        var noise = SignalSynthesizer.Synthesize([new Tone(0, 0, 0)], Waveform.Sine, 300, 1, 0, 1, new Random(9));

        Assert.Null(Autocorrelation.Of(noise, 50).Period);
    }

    [Fact]
    public void AnAlternatingSeriesAnticorrelatesAtLagOne()
    {
        var coefficients = Autocorrelation.Of([1, -1, 1, -1, 1, -1, 1, -1], 3).Coefficients;

        Assert.True(coefficients[1] < -0.8);
        Assert.True(coefficients[2] > 0.5);
    }

    [Fact]
    public void TheChartHasARowPerLagWithSignedBars()
    {
        var chart = Autocorrelation.Of(Sine(10, 100), 8).Chart(10);

        Assert.Equal(9, chart.Count);
        Assert.Contains("|##########", chart[0]);
        Assert.Contains("-|", chart[7]);
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => Autocorrelation.Of([1, 2, 3], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Autocorrelation.Of(Sine(10, 50), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Autocorrelation.Of(Sine(10, 50), 50));
        Assert.Throws<InvalidOperationException>(() => Autocorrelation.Of([3, 3, 3, 3, 3], 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Autocorrelation.Of(Sine(10, 50), 5).Chart(0));
    }
}
