using Halcyon.Domain.Graphs;

namespace Halcyon.Tests.Domain.Graphs;

public class TransitionModelTests
{
    private const string Weather = "sunny -> sunny : 0.8\nsunny -> rainy : 0.2\nrainy -> sunny : 0.4\nrainy -> rainy : 0.6";

    private static TransitionModel Model(string text) => TransitionModel.From(TextGraph.Parse(text));

    [Fact]
    public void TheStationaryDistributionOfTheWeatherChainIsTwoThirdsOneThird()
    {
        var shares = Model(Weather).Stationary();

        Assert.Equal(2.0 / 3, shares[0], 9);
        Assert.Equal(1.0 / 3, shares[1], 9);
    }

    [Fact]
    public void WeightsAreScaledSoRowsNeedNotAddToOne() =>
        Assert.Equal(2.0 / 3, Model("sunny -> sunny : 8\nsunny -> rainy : 2\nrainy -> sunny : 4\nrainy -> rainy : 6").Stationary()[0], 9);

    [Fact]
    public void ACycleSettlesToEqualSharesDespitePeriodicity() =>
        Assert.All(Model("a -> b\nb -> c\nc -> a").Stationary(), share => Assert.Equal(1.0 / 3, share, 9));

    [Fact]
    public void AfterOneStepIsTheStartingRow() => Assert.Equal([0.4, 0.6], Model(Weather).After("rainy", 1));

    [Fact]
    public void AfterZeroStepsIsThePointMass() => Assert.Equal([1.0, 0.0], Model(Weather).After("sunny", 0));

    [Fact]
    public void AfterManyStepsApproachesTheStationaryShares() => Assert.Equal(2.0 / 3, Model(Weather).After("rainy", 200)[0], 9);

    [Fact]
    public void NodesWithoutExitsAreAbsorbing()
    {
        var model = Model("a -> b\na -> c\nb -> c");

        Assert.Equal(["c"], model.AbsorbingNodes());
        Assert.Equal(1, model.After("a", 10)[2], 2);
        Assert.Equal(1, model.Stationary()[2], 6);
    }

    [Fact]
    public void AWalkStartsAtTheStartHasTheRightLengthAndFollowsEdges()
    {
        var path = Model("a -> b\nb -> c\nc -> a").Walk("a", 6, new Random(1));

        Assert.Equal(["a", "b", "c", "a", "b", "c", "a"], path);
    }

    [Fact]
    public void WalkFrequenciesMatchTheStationaryShares()
    {
        var path = Model(Weather).Walk("sunny", 5000, new Random(2));

        Assert.InRange(path.Count(node => node == "sunny") / 5001.0, 0.62, 0.72);
    }

    [Fact]
    public void BadInputIsRefused()
    {
        var model = Model(Weather);

        Assert.Throws<ArgumentException>(() => model.After("x", 1));
        Assert.Throws<ArgumentException>(() => model.Walk("x", 1, new Random()));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.After("sunny", -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Walk("sunny", 10_001, new Random()));
        Assert.Throws<ArgumentException>(() => Model(string.Empty));
    }
}
