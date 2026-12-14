using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Tests.Domain.Calculation.Statistics;

public class MultipleRegressionTests
{
    private static IReadOnlyList<IReadOnlyList<double>> Rows(params double[][] rows) => rows;

    private static IReadOnlyList<IReadOnlyList<double>> Noisy()
    {
        var random = new Random(5);
        return [.. Enumerable.Range(0, 60).Select(i =>
        {
            var x1 = random.NextDouble() * 10;
            var x2 = random.NextDouble() * 5;
            return (IReadOnlyList<double>)[1 + (2 * x1) + (3 * x2) + ((random.NextDouble() - 0.5) * 0.5), x1, x2];
        })];
    }

    [Fact]
    public void ItRecoversAnExactPlane()
    {
        var rows = Enumerable.Range(0, 20).Select(i => (IReadOnlyList<double>)[1 + (2 * i) + (3 * (i % 4)), i, i % 4]).ToList();

        var model = MultipleRegression.Fit(rows);

        Assert.Equal([1.0, 2.0, 3.0], model.Terms.Select(t => Math.Round(t.Value, 6)));
        Assert.Equal(1, model.RSquared, 9);
        Assert.Equal(0, model.FPValue);
    }

    [Fact]
    public void ItRecoversNoisyCoefficientsWithinTheirErrors()
    {
        var model = MultipleRegression.Fit(Noisy());

        Assert.InRange(model.Terms[0].Value, 0.7, 1.3);
        Assert.InRange(model.Terms[1].Value, 1.97, 2.03);
        Assert.InRange(model.Terms[2].Value, 2.95, 3.05);
        Assert.True(model.Terms.All(t => t.PValue < 0.001));
        Assert.True(model.RSquared > 0.99);
        Assert.True(model.AdjustedRSquared <= model.RSquared);
        Assert.Equal((2, 57), model.FDegrees);
    }

    [Fact]
    public void AnIrrelevantPredictorIsNotSignificant()
    {
        var random = new Random(9);
        var rows = Enumerable.Range(0, 80).Select(i =>
        {
            var x1 = random.NextDouble() * 10;
            return (IReadOnlyList<double>)[5 + (2 * x1) + ((random.NextDouble() - 0.5) * 2), x1, random.NextDouble()];
        }).ToList();

        var model = MultipleRegression.Fit(rows);

        Assert.True(model.Terms[1].PValue < 0.001);
        Assert.True(model.Terms[2].PValue > 0.05);
    }

    [Fact]
    public void ASimpleLineMatchesTheClosedForm()
    {
        var model = MultipleRegression.Fit(Rows([2, 1], [4, 2], [5, 3], [4, 4], [5, 5]));

        Assert.Equal(2.2, model.Terms[0].Value, 9);
        Assert.Equal(0.6, model.Terms[1].Value, 9);
        Assert.Equal(0.6, model.RSquared, 9);
    }

    [Fact]
    public void PredictionsUseTheFit()
    {
        var model = MultipleRegression.Fit(Rows([2, 1], [4, 2], [5, 3], [4, 4], [5, 5]));

        Assert.Equal(2.2 + (0.6 * 10), model.Predict([10]), 9);
    }

    [Fact]
    public void CollinearPredictorsAreRefused() =>
        Assert.Throws<ArgumentException>(() => MultipleRegression.Fit(Enumerable.Range(0, 10).Select(i => (IReadOnlyList<double>)[i, i, 2 * i]).ToList()));

    [Fact]
    public void TooFewRowsAreRefused() => Assert.Throws<ArgumentException>(() => MultipleRegression.Fit(Rows([1, 2, 3], [2, 3, 4], [3, 4, 6])));

    [Fact]
    public void ARowWithoutPredictorsIsRefused() => Assert.Throws<ArgumentException>(() => MultipleRegression.Fit(Rows([1], [2], [3])));

    [Fact]
    public void WrongPredictionWidthIsRefused() => Assert.Throws<ArgumentException>(() => MultipleRegression.Fit(Rows([2, 1], [4, 2], [5, 3], [4, 4])).Predict([1, 2]));
}
