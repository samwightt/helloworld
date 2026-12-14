using Halcyon.Domain.Ranking;

namespace Halcyon.Tests.Domain.Ranking;

public class PairwiseRatingsTests
{
    private static IReadOnlyList<MatchResult> Results(string text) => PairwiseRatings.Parse(text);

    [Fact]
    public void ParsingReadsWinnersLosersAndDraws()
    {
        var results = Results("# games\nann bob\n\nbob cy draw\n");

        Assert.Equal([new MatchResult("ann", "bob", false), new MatchResult("bob", "cy", true)], results);
    }

    [Theory]
    [InlineData("ann")]
    [InlineData("ann bob tie")]
    [InlineData("ann ann")]
    [InlineData("")]
    public void BadResultsAreRefused(string text) => Assert.Throws<FormatException>(() => Results(text));

    [Fact]
    public void EloMovesTheWinnerUpAndTheLoserDownByTheSameAmount()
    {
        var ratings = PairwiseRatings.Rate(Results("ann bob"), RatingMethod.Elo, 32, 1000);

        Assert.Equal(["ann", "bob"], ratings.Select(r => r.Name));
        Assert.Equal(1016, ratings[0].Score, 9);
        Assert.Equal(984, ratings[1].Score, 9);
    }

    [Fact]
    public void ADrawBetweenEqualsChangesNothing()
    {
        var ratings = PairwiseRatings.Rate(Results("ann bob draw"), RatingMethod.Elo);

        Assert.All(ratings, r => Assert.Equal(1000, r.Score, 9));
    }

    [Fact]
    public void EloRatingsConserveTheTotal()
    {
        var ratings = PairwiseRatings.Rate(Results("a b\nb c\nc a\na c\nb a"), RatingMethod.Elo);

        Assert.Equal(3000, ratings.Sum(r => r.Score), 6);
    }

    [Fact]
    public void RecordsAreCounted()
    {
        var ann = PairwiseRatings.Rate(Results("ann bob\nann cy\nbob ann draw\ncy ann"), RatingMethod.Elo).Single(r => r.Name == "ann");

        Assert.Equal((4, 2, 1, 1), (ann.Games, ann.Wins, ann.Draws, ann.Losses));
    }

    [Fact]
    public void BradleyTerryIgnoresTheOrderOfResults()
    {
        var forward = PairwiseRatings.Rate(Results("a b\nb c\na c\nc b\nb a"), RatingMethod.BradleyTerry);
        var backward = PairwiseRatings.Rate(Results("b a\nc b\na c\nb c\na b"), RatingMethod.BradleyTerry);

        foreach (var rating in forward)
        {
            Assert.Equal(rating.Score, backward.Single(r => r.Name == rating.Name).Score, 6);
        }
    }

    [Fact]
    public void BradleyTerryRanksTheDominantPlayerFirstAndCentresTheScale()
    {
        var ratings = PairwiseRatings.Rate(Results("a b\na b\na c\nb c\nb c\nc b\nb a"), RatingMethod.BradleyTerry);

        Assert.Equal("a", ratings[0].Name);
        Assert.Equal(1000, ratings.Average(r => r.Score), 6);
    }

    [Fact]
    public void ANeverBeatenPlayerStaysFinite()
    {
        var ratings = PairwiseRatings.Rate(Results("a b\na b\na b"), RatingMethod.BradleyTerry);

        Assert.All(ratings, r => Assert.True(double.IsFinite(r.Score)));
        Assert.True(ratings[0].Score > ratings[1].Score);
    }

    [Fact]
    public void ExpectedScoreFollowsTheEloCurve()
    {
        Assert.Equal(0.5, PairwiseRatings.ExpectedScore(1000, 1000), 9);
        Assert.Equal(10.0 / 11, PairwiseRatings.ExpectedScore(1400, 1000), 9);
    }

    [Fact]
    public void ANonPositiveKIsRefused() => Assert.Throws<ArgumentException>(() => PairwiseRatings.Rate(Results("a b"), RatingMethod.Elo, 0));
}
