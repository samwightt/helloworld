using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class SchellingModelTests
{
    private static SchellingModel Model(int seed = 2, int size = 30, double vacancy = 0.1) => SchellingModel.Create(size, vacancy, new Random(seed));

    [Fact]
    public void ARandomStartIsMixed() => Assert.InRange(Model().Segregation, 0.4, 0.6);

    [Fact]
    public void ThereAreRoughlyTheRightNumberOfResidents()
    {
        var model = Model(1, 50, 0.2);

        Assert.InRange(model.Residents, 1800, 2200);
    }

    [Fact]
    public void WithNoPreferenceNobodyMoves()
    {
        var model = Model();
        var before = model.Render();

        var rounds = model.Run(50, 0);

        Assert.Equal(0, rounds);
        Assert.Equal(before, model.Render());
    }

    [Theory]
    [InlineData(0.3)]
    [InlineData(0.4)]
    [InlineData(0.5)]
    public void MildPreferencesSegregateTheGrid(double tolerance)
    {
        var model = Model();

        model.Run(200, tolerance);

        Assert.True(model.Segregation > 0.7, $"segregation {model.Segregation}");
        Assert.Equal(1, model.ContentShare(tolerance), 9);
    }

    [Fact]
    public void ResidentsWhoDemandOnlyLikeNeighboursNeverSettle()
    {
        var model = Model(2, 30, 0.05);

        var rounds = model.Run(30, 1);

        Assert.Equal(30, rounds);
        Assert.True(model.ContentShare(1) < 0.2);
    }

    [Fact]
    public void MovingKeepsTheNumberOfResidentsAndKinds()
    {
        var model = Model();
        var before = string.Concat(model.Render());

        model.Run(20, 0.5);
        var after = string.Concat(model.Render());

        Assert.Equal(before.Count(c => c == 'X'), after.Count(c => c == 'X'));
        Assert.Equal(before.Count(c => c == 'O'), after.Count(c => c == 'O'));
        Assert.Equal(before.Count(c => c == '.'), after.Count(c => c == '.'));
    }

    [Fact]
    public void TheSameSeedGivesTheSameOutcome()
    {
        var first = Model(7);
        var second = Model(7);
        first.Run(30, 0.4);
        second.Run(30, 0.4);

        Assert.Equal(first.Render(), second.Render());
    }

    [Fact]
    public void RenderDrawsASquareOfThreeSymbols()
    {
        var lines = Model(1, 12).Render();

        Assert.Equal(12, lines.Count);
        Assert.All(lines, line => Assert.Equal(12, line.Length));
        Assert.All(string.Concat(lines), c => Assert.Contains(c, "XO."));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(1, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(1, 151));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(1, 30, 0.01));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model(1, 30, 0.95));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model().Run(-1, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model().Run(1, 1.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model().Run(5001, 0.5));
    }
}
