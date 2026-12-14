using System.Globalization;
using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The classic SIR epidemic model, with the population split into susceptible, infected and recovered fractions: dS/dt = −βSI, dI/dt = βSI − γI, dR/dt = γI, integrated with fourth-order Runge-Kutta.</summary>
internal sealed class EpidemicModel
{
    /// <summary>The most days that may be simulated.</summary>
    public const int MostDays = 10_000;

    /// <summary>The smallest side of the chart.</summary>
    public const int LeastSide = 10;

    /// <summary>The largest side of the chart.</summary>
    public const int MostSide = 200;

    private const int StepsPerDay = 20;

    private EpidemicModel(double beta, double gamma, IReadOnlyList<(double S, double I, double R)> days)
    {
        Beta = beta;
        Gamma = gamma;
        Days = days;
    }

    /// <summary>Gets the infection rate β per day.</summary>
    public double Beta { get; }

    /// <summary>Gets the recovery rate γ per day.</summary>
    public double Gamma { get; }

    /// <summary>Gets the basic reproduction number R₀ = β/γ: how many people one case infects in a fully susceptible population.</summary>
    public double BasicReproduction => Beta / Gamma;

    /// <summary>Gets the susceptible, infected and recovered fractions at the end of each day, starting with day 0.</summary>
    public IReadOnlyList<(double S, double I, double R)> Days { get; }

    /// <summary>Gets the day on which the most people were infected at once.</summary>
    public int PeakDay => Enumerable.Range(0, Days.Count).MaxBy(day => Days[day].I);

    /// <summary>Gets the largest infected fraction.</summary>
    public double PeakInfected => Days[PeakDay].I;

    /// <summary>Gets the fraction of the population infected during the simulation: everyone no longer susceptible, except those who were immune on day 0.</summary>
    public double AttackRate => 1 - Days[^1].S - Days[0].R;

    /// <summary>Gets the herd-immunity threshold 1 − 1/R₀: the immune fraction above which the disease cannot spread (0 when R₀ ≤ 1).</summary>
    public double HerdImmunity => BasicReproduction <= 1 ? 0 : 1 - 1 / BasicReproduction;

    /// <summary>Runs the model.</summary>
    /// <param name="beta">The infection rate per day (positive).</param>
    /// <param name="gamma">The recovery rate per day (positive); 1/γ is the days a case stays infectious.</param>
    /// <param name="initiallyInfected">The infected fraction on day 0, above 0 and below 1.</param>
    /// <param name="vaccinated">The fraction immune on day 0, from 0 to below the susceptible remainder.</param>
    /// <param name="days">How many days to simulate.</param>
    /// <returns>The simulated model.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range, or the initial fractions leave no one susceptible.</exception>
    public static EpidemicModel Run(double beta, double gamma, double initiallyInfected, double vaccinated, int days)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(beta, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(gamma, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(initiallyInfected, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(initiallyInfected, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(vaccinated);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(initiallyInfected + vaccinated, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(days, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(days, MostDays);
        (double S, double I) Slope(double s, double i) => (-beta * s * i, beta * s * i - gamma * i);
        var (susceptible, infected) = (1 - initiallyInfected - vaccinated, initiallyInfected);
        var recovered = vaccinated;
        var series = new List<(double S, double I, double R)>(days + 1) { (susceptible, infected, recovered) };
        const double dt = 1.0 / StepsPerDay;
        for (var day = 0; day < days; day++)
        {
            for (var step = 0; step < StepsPerDay; step++)
            {
                var k1 = Slope(susceptible, infected);
                var k2 = Slope(susceptible + k1.S * dt / 2, infected + k1.I * dt / 2);
                var k3 = Slope(susceptible + k2.S * dt / 2, infected + k2.I * dt / 2);
                var k4 = Slope(susceptible + k3.S * dt, infected + k3.I * dt);
                susceptible += dt / 6 * (k1.S + 2 * k2.S + 2 * k3.S + k4.S);
                infected += dt / 6 * (k1.I + 2 * k2.I + 2 * k3.I + k4.I);
            }

            recovered = 1 - susceptible - infected;
            series.Add((susceptible, infected, recovered));
        }

        return new EpidemicModel(beta, gamma, series);
    }

    /// <summary>Draws the three curves against time, with <c>S</c> for susceptible, <c>I</c> for infected and <c>R</c> for recovered.</summary>
    /// <param name="width">The chart columns.</param>
    /// <param name="height">The chart rows.</param>
    /// <returns>The chart lines, then a legend line.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The chart is out of range.</exception>
    public IReadOnlyList<string> Render(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        var canvas = new PlotCanvas(width, height, 0, Days.Count - 1, 0, 1);
        for (var column = 0; column < width; column++)
        {
            var day = Days[(int)Math.Round(column * (Days.Count - 1.0) / (width - 1))];
            canvas.PutInColumn(column, day.S, 'S');
            canvas.PutInColumn(column, day.R, 'R');
            canvas.PutInColumn(column, day.I, 'I');
        }

        return [.. canvas.Lines(), $"day 0 to {Days.Count - 1}, share of population 0 to 1  (S susceptible, I infected, R recovered)"];
    }

    /// <summary>Summarises the epidemic in three lines.</summary>
    /// <returns>The reproduction number and herd-immunity threshold, the peak, and the overall share infected.</returns>
    public IReadOnlyList<string> Report()
    {
        static string Percent(double fraction) => (fraction * 100).ToString("0.#", CultureInfo.InvariantCulture) + "%";
        return
        [
            $"R0 {BasicReproduction.ToString("0.##", CultureInfo.InvariantCulture)}; herd immunity at {Percent(HerdImmunity)}",
            $"peak: {Percent(PeakInfected)} infected on day {PeakDay}",
            $"infected overall by day {Days.Count - 1}: {Percent(AttackRate)}",
        ];
    }
}
