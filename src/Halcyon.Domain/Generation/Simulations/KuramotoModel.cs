using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>The Kuramoto model of synchronisation: many oscillators, each with its own natural frequency, pulled towards the crowd's mean phase. Below a critical coupling they drift independently; above it a growing share locks together, like fireflies flashing in step.</summary>
internal sealed class KuramotoModel
{
    /// <summary>The fewest oscillators.</summary>
    public const int LeastOscillators = 2;

    /// <summary>The most oscillators.</summary>
    public const int MostOscillators = 5000;

    /// <summary>The longest simulated duration, in time units.</summary>
    public const double MostDuration = 200;

    /// <summary>The time advanced by one integration step.</summary>
    public const double TimeStep = 0.05;

    private readonly double[] phase;
    private readonly double[] frequency;

    private KuramotoModel(double[] phase, double[] frequency)
    {
        this.phase = phase;
        this.frequency = frequency;
    }

    /// <summary>Gets the number of oscillators.</summary>
    public int Count => phase.Length;

    /// <summary>Gets the order parameter r in 0..1: 0 when the phases are spread evenly round the circle, 1 when every oscillator is in step.</summary>
    public double Order => Mean().R;

    /// <summary>Gets the critical coupling above which synchrony appears, for normally distributed frequencies of the given spread.</summary>
    /// <param name="spread">The standard deviation of the natural frequencies.</param>
    /// <returns>The coupling <c>2 / (pi * g(0))</c> where <c>g(0)</c> is the density of the frequencies at their mean.</returns>
    public static double CriticalCoupling(double spread) => spread * Math.Sqrt(8 / Math.PI);

    /// <summary>Creates a crowd with random phases and normally distributed natural frequencies centred on zero.</summary>
    /// <param name="count">The number of oscillators, from <see cref="LeastOscillators" /> to <see cref="MostOscillators" />.</param>
    /// <param name="spread">The standard deviation of the natural frequencies; not negative.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The model, before any time has passed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The count is out of range or <paramref name="spread" /> is negative.</exception>
    public static KuramotoModel Create(int count, double spread, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, LeastOscillators);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MostOscillators);
        ArgumentOutOfRangeException.ThrowIfNegative(spread);
        ArgumentNullException.ThrowIfNull(random);
        var phase = new double[count];
        var frequency = new double[count];
        for (var i = 0; i < count; i++)
        {
            phase[i] = random.NextDouble() * 2 * Math.PI;
            frequency[i] = spread * Distributions.Normal(random);
        }

        return new KuramotoModel(phase, frequency);
    }

    /// <summary>Lets time pass, recording the order parameter after every step.</summary>
    /// <param name="coupling">How strongly each oscillator is pulled towards the mean phase; not negative.</param>
    /// <param name="duration">The time to simulate, up to <see cref="MostDuration" />.</param>
    /// <returns>The order parameter after each step.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The coupling is negative or the duration is out of range.</exception>
    public IReadOnlyList<double> Run(double coupling, double duration)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(coupling);
        ArgumentOutOfRangeException.ThrowIfNegative(duration);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(duration, MostDuration);
        var steps = (int)Math.Round(duration / TimeStep);
        var history = new double[steps];
        for (var step = 0; step < steps; step++)
        {
            var (r, psi) = Mean();
            for (var i = 0; i < phase.Length; i++)
            {
                phase[i] += TimeStep * (frequency[i] + (coupling * r * Math.Sin(psi - phase[i])));
            }

            history[step] = Mean().R;
        }

        return history;
    }

    /// <summary>Counts the oscillators in equal slices of the phase circle.</summary>
    /// <param name="bins">The number of slices; at least 1.</param>
    /// <returns>The count in each slice, starting at phase 0.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bins" /> is less than 1.</exception>
    public int[] Histogram(int bins)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(bins, 1);
        var counts = new int[bins];
        foreach (var value in phase)
        {
            var wrapped = value - (2 * Math.PI * Math.Floor(value / (2 * Math.PI)));
            counts[Math.Min(bins - 1, (int)(wrapped / (2 * Math.PI) * bins))]++;
        }

        return counts;
    }

    /// <summary>Renders the phase circle as a bar chart of how many oscillators sit in each slice.</summary>
    /// <param name="bins">The number of slices.</param>
    /// <param name="width">The columns the fullest bar spans.</param>
    /// <returns>One line per slice, labelled with its starting angle in degrees.</returns>
    public string RenderPhases(int bins, int width)
    {
        var counts = Histogram(bins);
        var points = counts.Select((count, i) => new DataPoint(string.Create(CultureInfo.InvariantCulture, $"{i * 360 / bins,3}°"), count)).ToList();
        return TextChart.Bars(points, width, '#');
    }

    /// <summary>Settles a fresh crowd at each coupling and measures how synchronised it ends up.</summary>
    /// <param name="count">The number of oscillators.</param>
    /// <param name="spread">The standard deviation of the natural frequencies.</param>
    /// <param name="couplings">The coupling strengths to try.</param>
    /// <param name="duration">The time to simulate at each coupling.</param>
    /// <param name="seed">The seed, so every coupling starts from the same crowd.</param>
    /// <returns>The mean order parameter over the last third of each run, in the order of <paramref name="couplings" />.</returns>
    public static IReadOnlyList<double> Sweep(int count, double spread, IReadOnlyList<double> couplings, double duration, int seed)
    {
        return [.. couplings.Select(coupling =>
        {
            var history = Create(count, spread, new Random(seed)).Run(coupling, duration);
            var tail = history.Skip(history.Count * 2 / 3).ToList();
            return tail.Count == 0 ? 0 : tail.Average();
        })];
    }

    private (double R, double Psi) Mean()
    {
        double cos = 0, sin = 0;
        foreach (var value in phase)
        {
            cos += Math.Cos(value);
            sin += Math.Sin(value);
        }

        cos /= phase.Length;
        sin /= phase.Length;
        return (Math.Sqrt((cos * cos) + (sin * sin)), Math.Atan2(sin, cos));
    }
}
