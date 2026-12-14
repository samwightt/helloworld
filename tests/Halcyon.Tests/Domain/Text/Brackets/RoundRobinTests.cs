using Halcyon.Domain.Text.Brackets;

namespace Halcyon.Tests.Domain.Text.Brackets;

public class RoundRobinTests
{
    private static string[] Names(int count) => Enumerable.Range(1, count).Select(n => $"p{n}").ToArray();

    [Theory]
    [InlineData(2, 1)]
    [InlineData(4, 3)]
    [InlineData(6, 5)]
    [InlineData(5, 5)]
    [InlineData(7, 7)]
    public void Schedule_HasTheRightNumberOfRounds(int entrants, int rounds) =>
        Assert.Equal(rounds, RoundRobin.Schedule(Names(entrants), false).Count);

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(9)]
    public void Schedule_HasEveryPairExactlyOnce(int count)
    {
        var pairs = RoundRobin.Schedule(Names(count), false)
            .SelectMany(round => round.Matches).Select(match => string.Join('|', new[] { match.Home, match.Away }.Order())).ToArray();

        Assert.Equal(count * (count - 1) / 2, pairs.Length);
        Assert.Equal(pairs.Length, pairs.Distinct().Count());
    }

    [Fact]
    public void Schedule_HasNobodyPlayingTwiceInARound()
    {
        foreach (var round in RoundRobin.Schedule(Names(8), false))
        {
            var players = round.Matches.SelectMany(match => new[] { match.Home, match.Away }).ToArray();

            Assert.Equal(players.Length, players.Distinct().Count());
        }
    }

    [Fact]
    public void Schedule_RestsEachEntrantOnceWhenOdd()
    {
        var rests = RoundRobin.Schedule(Names(5), false).Select(round => round.Rest).ToArray();

        Assert.Equal(5, rests.Distinct().Count());
        Assert.All(rests, rest => Assert.NotNull(rest));
    }

    [Fact]
    public void Schedule_HasNoRestWhenEven() => Assert.All(RoundRobin.Schedule(Names(6), false), round => Assert.Null(round.Rest));

    [Fact]
    public void Schedule_DoubleAddsAReturnLegWithHomeAndAwaySwapped()
    {
        var rounds = RoundRobin.Schedule(Names(4), true);

        Assert.Equal(6, rounds.Count);
        Assert.Equal(rounds[0].Matches.Select(m => (m.Away, m.Home)), rounds[3].Matches);
    }

    [Fact]
    public void Schedule_KeepsHomeAndAwayRoughlyBalancedForTheFixedEntrant()
    {
        var home = RoundRobin.Schedule(Names(6), false).Count(round => round.Matches.Any(m => m.Home == "p1"));

        Assert.InRange(home, 2, 3);
    }

    [Fact]
    public void Schedule_RejectsBadEntrants()
    {
        Assert.Throws<ArgumentNullException>(() => RoundRobin.Schedule(null!, false));
        Assert.Throws<ArgumentException>(() => RoundRobin.Schedule(["a"], false));
        Assert.Throws<ArgumentException>(() => RoundRobin.Schedule(Names(65), false));
        Assert.Throws<ArgumentException>(() => RoundRobin.Schedule(["a", "a"], false));
    }
}
