using System.Globalization;

namespace Halcyon.Domain.Calculation;

/// <summary>How a signal is tapered before it is analysed: a window reduces the "leakage" that blurs a tone which does not fit a whole number of cycles.</summary>
internal enum SpectrumWindow
{
    /// <summary>No tapering.</summary>
    Rectangular,

    /// <summary>A raised-cosine (Hann) taper.</summary>
    Hann,
}

/// <summary>One frequency component of a signal.</summary>
/// <param name="Frequency">The frequency in hertz (cycles per unit of time).</param>
/// <param name="Amplitude">How large that sinusoid is, in the units of the signal.</param>
/// <param name="Phase">The phase in radians, where 0 is a cosine.</param>
internal sealed record SpectralLine(double Frequency, double Amplitude, double Phase);

/// <summary>The frequency spectrum of a sampled signal, found with a discrete Fourier transform.</summary>
internal sealed class SpectrumAnalysis
{
    /// <summary>The fewest samples.</summary>
    public const int LeastSamples = 4;

    /// <summary>The most samples (the transform costs the square of this).</summary>
    public const int MostSamples = 4096;

    private const double Tie = 1e-9;

    private SpectrumAnalysis(IReadOnlyList<SpectralLine> lines, double sampleRate, int samples)
    {
        Lines = lines;
        SampleRate = sampleRate;
        Samples = samples;
    }

    /// <summary>Gets the spectral lines from 0 hertz up to the Nyquist frequency, one per bin.</summary>
    public IReadOnlyList<SpectralLine> Lines { get; }

    /// <summary>Gets the sampling rate.</summary>
    public double SampleRate { get; }

    /// <summary>Gets the number of samples analysed.</summary>
    public int Samples { get; }

    /// <summary>Gets the gap between bins in hertz, which is the finest frequency the signal can resolve.</summary>
    public double Resolution => SampleRate / Samples;

    /// <summary>Parses a signal written as numbers separated by whitespace or commas.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The samples.</returns>
    /// <exception cref="FormatException">A token is not a finite number.</exception>
    /// <exception cref="ArgumentException">There are too few or too many samples.</exception>
    public static IReadOnlyList<double> ParseSamples(string text)
    {
        var samples = new List<double>();
        foreach (var token in text.Split([' ', '\t', '\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
            {
                throw new FormatException($"'{token}' is not a number.");
            }

            samples.Add(value);
        }

        CheckCount(samples.Count);
        return samples;
    }

    /// <summary>Analyses a signal.</summary>
    /// <param name="samples">The samples, <see cref="LeastSamples" /> to <see cref="MostSamples" /> of them.</param>
    /// <param name="sampleRate">The sampling rate in hertz, above zero.</param>
    /// <param name="window">The taper to apply first.</param>
    /// <returns>The spectrum; amplitudes are corrected for the window so a pure tone reports its true size.</returns>
    /// <exception cref="ArgumentException">The sample count is out of range.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not above zero.</exception>
    public static SpectrumAnalysis Of(IReadOnlyList<double> samples, double sampleRate, SpectrumWindow window)
    {
        CheckCount(samples.Count);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(sampleRate, 0);
        var n = samples.Count;
        var weights = Enumerable.Range(0, n).Select(i => window == SpectrumWindow.Hann ? 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / n) : 1.0).ToArray();
        var tapered = Enumerable.Range(0, n).Select(i => samples[i] * weights[i]).ToArray();
        var gain = weights.Sum() / n;
        var lines = new List<SpectralLine>();
        for (var k = 0; k <= n / 2; k++)
        {
            double re = 0, im = 0;
            for (var t = 0; t < n; t++)
            {
                var angle = 2 * Math.PI * k * t / n;
                re += tapered[t] * Math.Cos(angle);
                im -= tapered[t] * Math.Sin(angle);
            }

            var scale = k == 0 || (n % 2 == 0 && k == n / 2) ? 1.0 / n : 2.0 / n;
            lines.Add(new SpectralLine(k * sampleRate / n, Math.Sqrt(re * re + im * im) * scale / gain, Math.Atan2(im, re)));
        }

        return new SpectrumAnalysis(lines, sampleRate, n);
    }

    /// <summary>Finds the strongest peaks, meaning bins larger than both neighbours (a tie, which windowing makes of a steady offset and its first neighbour, goes to the lower frequency).</summary>
    /// <param name="count">How many to return.</param>
    /// <param name="threshold">Ignore peaks below this fraction of the strongest line (0 to 1).</param>
    /// <returns>The peaks, strongest first.</returns>
    public IReadOnlyList<SpectralLine> Peaks(int count, double threshold = 0.01)
    {
        var strongest = Lines.Max(line => line.Amplitude);
        return [.. Enumerable.Range(0, Lines.Count)
            .Where(i => Lines[i].Amplitude > strongest * threshold
                && (i == 0 || Lines[i].Amplitude > Lines[i - 1].Amplitude * (1 + Tie))
                && (i == Lines.Count - 1 || Lines[i].Amplitude >= Lines[i + 1].Amplitude * (1 - Tie)))
            .Select(i => Lines[i])
            .OrderByDescending(line => line.Amplitude)
            .Take(count)];
    }

    /// <summary>Summarises the strongest peaks as text.</summary>
    /// <param name="top">How many peaks to list.</param>
    /// <returns>A heading line, then one line per peak with its frequency, amplitude and phase.</returns>
    public IReadOnlyList<string> Report(int top) =>
    [
        $"{Samples} samples at {SampleRate.ToString("G6", CultureInfo.InvariantCulture)} Hz, resolution {Resolution.ToString("G4", CultureInfo.InvariantCulture)} Hz",
        .. Peaks(top).Select(peak => $"{peak.Frequency.ToString("0.####", CultureInfo.InvariantCulture)} Hz  amplitude {peak.Amplitude.ToString("0.###", CultureInfo.InvariantCulture)}  phase {(Math.Round(peak.Phase, 2) + 0.0).ToString("0.##", CultureInfo.InvariantCulture)}"),
    ];

    /// <summary>Draws the spectrum as horizontal bars, one row per group of bins (the largest amplitude in the group).</summary>
    /// <param name="rows">The most rows to draw.</param>
    /// <param name="width">The longest bar.</param>
    /// <returns>One line per row: the frequency, the bar and the amplitude.</returns>
    public IReadOnlyList<string> Chart(int rows, int width)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        var group = (int)Math.Ceiling(Lines.Count / (double)rows);
        var strongest = Math.Max(Lines.Max(line => line.Amplitude), 1e-300);
        var result = new List<string>();
        for (var start = 0; start < Lines.Count; start += group)
        {
            var best = Lines.Skip(start).Take(group).MaxBy(line => line.Amplitude)!;
            var bar = new string('#', (int)Math.Round(best.Amplitude / strongest * width));
            result.Add($"{best.Frequency.ToString("0.###", CultureInfo.InvariantCulture),8} Hz |{bar} {best.Amplitude.ToString("0.###", CultureInfo.InvariantCulture)}");
        }

        return result;
    }

    private static void CheckCount(int count)
    {
        if (count is < LeastSamples or > MostSamples)
        {
            throw new ArgumentException($"A spectrum needs {LeastSamples} to {MostSamples} samples, not {count}.");
        }
    }
}
