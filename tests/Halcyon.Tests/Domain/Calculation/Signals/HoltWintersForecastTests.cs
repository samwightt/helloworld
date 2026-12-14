using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class HoltWintersForecastTests
{
    [Fact]
    public void ALineContinuesAsALine()
    {
        var forecast = HoltWintersForecast.Of(Enumerable.Range(0, 20).Select(i => 3.0 + (2 * i)).ToList(), 3);

        Assert.Equal([43.0, 45.0, 47.0], forecast.Values.Select(v => Math.Round(v, 6)));
        Assert.Null(forecast.Gamma);
        Assert.True(forecast.Rmse < 1e-6);
    }

    [Fact]
    public void ARepeatingPatternContinues()
    {
        var pattern = new[] { 1.0, 5.0, 3.0, 8.0 };
        var series = Enumerable.Range(0, 24).Select(i => pattern[i % 4]).ToList();

        var forecast = HoltWintersForecast.Of(series, 8, period: 4);

        Assert.Equal(pattern.Concat(pattern), forecast.Values.Select(v => Math.Round(v, 6)));
        Assert.NotNull(forecast.Gamma);
    }

    [Fact]
    public void TrendPlusSeasonContinuesBoth()
    {
        var pattern = new[] { 0.0, 4.0, 0.0, -4.0 };
        var series = Enumerable.Range(0, 24).Select(i => (0.5 * i) + pattern[i % 4]).ToList();

        var forecast = HoltWintersForecast.Of(series, 4, period: 4);

        for (var h = 0; h < 4; h++)
        {
            Assert.InRange(forecast.Values[h], (0.5 * (24 + h)) + pattern[h] - 0.3, (0.5 * (24 + h)) + pattern[h] + 0.3);
        }
    }

    [Fact]
    public void FixedFactorsAreUsedAsGiven()
    {
        var forecast = HoltWintersForecast.Of([1, 2, 4, 3, 5, 6], 2, alpha: 0.5, beta: 0.2);

        Assert.Equal(0.5, forecast.Alpha);
        Assert.Equal(0.2, forecast.Beta);
    }

    [Fact]
    public void SearchedFactorsBeatAPoorFixedChoice()
    {
        var series = Enumerable.Range(0, 30).Select(i => (1.5 * i) + ((i % 3) * 0.1)).ToList();

        Assert.True(HoltWintersForecast.Of(series, 1).Rmse <= HoltWintersForecast.Of(series, 1, alpha: 0.1, beta: 0.1).Rmse);
    }

    [Theory]
    [InlineData(2, 5, null, null)]
    [InlineData(10, 0, null, null)]
    [InlineData(10, 1001, null, null)]
    [InlineData(10, 5, 1, null)]
    [InlineData(10, 5, 6, null)]
    [InlineData(10, 5, null, 0.0)]
    [InlineData(10, 5, null, 1.5)]
    public void BadArgumentsAreRefused(int count, int ahead, int? period, double? alpha) =>
        Assert.Throws<ArgumentException>(() => HoltWintersForecast.Of(new double[count], ahead, period, alpha));
}
