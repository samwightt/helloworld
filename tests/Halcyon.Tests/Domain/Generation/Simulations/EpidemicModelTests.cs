using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class EpidemicModelTests
{
    private static EpidemicModel Classic(double vaccinated = 0, int days = 200) => EpidemicModel.Run(0.4, 0.1, 0.001, vaccinated, days);

    [Fact]
    public void ThereIsOneRowPerDayStartingWithTheInitialState()
    {
        var model = Classic(0.2, 50);

        Assert.Equal(51, model.Days.Count);
        Assert.Equal(0.799, model.Days[0].S, 12);
        Assert.Equal(0.001, model.Days[0].I, 12);
        Assert.Equal(0.2, model.Days[0].R, 12);
    }

    [Fact]
    public void TheThreeFractionsAlwaysSumToOne() => Assert.All(Classic(0.1).Days, d => Assert.Equal(1, d.S + d.I + d.R, 9));

    [Fact]
    public void SusceptiblesNeverIncreaseAndRecoveredNeverDecrease()
    {
        var days = Classic().Days;

        for (var day = 1; day < days.Count; day++)
        {
            Assert.True(days[day].S <= days[day - 1].S + 1e-12);
            Assert.True(days[day].R >= days[day - 1].R - 1e-12);
        }
    }

    [Fact]
    public void TheReproductionNumberAndHerdImmunityFollowFromTheRates()
    {
        var model = Classic();

        Assert.Equal(4, model.BasicReproduction, 12);
        Assert.Equal(0.75, model.HerdImmunity, 12);
        Assert.Equal(0, EpidemicModel.Run(0.05, 0.1, 0.01, 0, 10).HerdImmunity);
    }

    [Fact]
    public void ThePeakMatchesTheAnalyticValue()
    {
        // I_max = 1 - (1 + ln(R0)) / R0 for a seed of (almost) zero.
        var model = Classic();

        Assert.Equal(1 - (1 + Math.Log(4)) / 4, model.PeakInfected, 2);
    }

    [Fact]
    public void TheFinalSizeSatisfiesTheClassicRelation()
    {
        var model = Classic();

        Assert.Equal(1 - Math.Exp(-4 * model.AttackRate), model.AttackRate, 2);
    }

    [Fact]
    public void VaccinatingAboveHerdImmunityPreventsAnOutbreak()
    {
        var model = Classic(0.8);

        Assert.True(model.PeakInfected <= 0.001 + 1e-9);
        Assert.True(model.AttackRate < 0.01);
    }

    [Fact]
    public void AnEpidemicWithR0BelowOneFadesOut()
    {
        var model = EpidemicModel.Run(0.05, 0.1, 0.1, 0, 200);

        Assert.Equal(0, model.PeakDay);
        Assert.True(model.Days[^1].I < 1e-6);
    }

    [Fact]
    public void TheChartHasOneMarkPerCurveAndALegend()
    {
        var lines = Classic().Render(40, 12);

        Assert.Equal(13, lines.Count);
        Assert.Contains("S susceptible", lines[^1]);
        var picture = string.Concat(lines.Take(12));
        Assert.Contains('S', picture);
        Assert.Contains('I', picture);
        Assert.Contains('R', picture);
    }

    [Fact]
    public void TheReportHasThreeLines() => Assert.Equal(
        ["R0 4; herd immunity at 75%", "peak: 40.4% infected on day 27", "infected overall by day 200: 98%"],
        Classic().Report());

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0, 0.1, 0.01, 0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0.4, 0, 0.01, 0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0.4, 0.1, 0, 0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0.4, 0.1, 0.5, 0.5, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0.4, 0.1, 0.01, -0.1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => EpidemicModel.Run(0.4, 0.1, 0.01, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Classic().Render(3, 12));
    }
}
