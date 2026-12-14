using System.Globalization;

namespace Halcyon.Domain.Calculation.Signals;

/// <summary>The waveform of a tone.</summary>
internal enum Waveform
{
    /// <summary>A sine wave.</summary>
    Sine,

    /// <summary>A square wave, high for half a cycle and low for the other half.</summary>
    Square,

    /// <summary>A rising sawtooth.</summary>
    Sawtooth,

    /// <summary>A triangle wave.</summary>
    Triangle,
}

/// <summary>One component of a synthesised signal.</summary>
/// <param name="Frequency">The frequency in hertz.</param>
/// <param name="Amplitude">The peak height.</param>
/// <param name="Phase">The phase offset in cycles (0.25 is a quarter of a cycle).</param>
internal sealed record Tone(double Frequency, double Amplitude, double Phase);

/// <summary>Builds test signals by adding tones, an offset and random noise, to feed to analysis tools such as <c>spectrum</c>, <c>fit</c> and <c>plot</c>.</summary>
internal static class SignalSynthesizer
{
    /// <summary>The most samples.</summary>
    public const int MostSamples = 100_000;

    /// <summary>Reads a tone written <c>frequency:amplitude</c> or <c>frequency:amplitude:phase</c>; the amplitude defaults to 1.</summary>
    /// <param name="text">The tone, such as <c>5:3</c> or <c>440</c>.</param>
    /// <returns>The tone.</returns>
    /// <exception cref="FormatException">The text is not one to three finite numbers separated by colons.</exception>
    public static Tone ParseTone(string text)
    {
        var parts = text.Split(':');
        if (parts.Length is < 1 or > 3
            || !TryNumber(parts[0], out var frequency)
            || (parts.Length > 1 && !TryNumber(parts[1], out _))
            || (parts.Length > 2 && !TryNumber(parts[2], out _)))
        {
            throw new FormatException($"'{text}' is not a tone; write it as frequency, frequency:amplitude or frequency:amplitude:phase.");
        }

        return new Tone(frequency, parts.Length > 1 ? double.Parse(parts[1], CultureInfo.InvariantCulture) : 1, parts.Length > 2 ? double.Parse(parts[2], CultureInfo.InvariantCulture) : 0);
    }

    /// <summary>Synthesises a signal.</summary>
    /// <param name="tones">The tones to add (at least one).</param>
    /// <param name="waveform">The shape of every tone.</param>
    /// <param name="samples">How many samples, 1 to <see cref="MostSamples" />.</param>
    /// <param name="sampleRate">The sampling rate in hertz, above zero.</param>
    /// <param name="offset">A constant added to every sample.</param>
    /// <param name="noise">The noise amplitude: each sample gets a uniform random value in ±<paramref name="noise" />.</param>
    /// <param name="random">The source of noise.</param>
    /// <returns>The samples.</returns>
    /// <exception cref="ArgumentException">There are no tones, or a number is not finite.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The samples or rate are out of range, or the noise is negative.</exception>
    public static IReadOnlyList<double> Synthesize(IReadOnlyList<Tone> tones, Waveform waveform, int samples, double sampleRate, double offset, double noise, Random random)
    {
        if (tones.Count == 0)
        {
            throw new ArgumentException("Give at least one tone.");
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(samples, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(samples, MostSamples);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(sampleRate, 0);
        ArgumentOutOfRangeException.ThrowIfNegative(noise);
        if (!double.IsFinite(offset) || !double.IsFinite(noise) || tones.Any(t => !double.IsFinite(t.Frequency) || !double.IsFinite(t.Amplitude) || !double.IsFinite(t.Phase)))
        {
            throw new ArgumentException("The tones, offset and noise must be finite numbers.");
        }

        return [.. Enumerable.Range(0, samples).Select(i =>
            offset
            + tones.Sum(tone => tone.Amplitude * Shape(waveform, tone.Frequency * i / sampleRate + tone.Phase))
            + (noise == 0 ? 0 : noise * (2 * random.NextDouble() - 1)))];
    }

    private static double Shape(Waveform waveform, double cycles)
    {
        var fraction = cycles - Math.Floor(cycles);
        return waveform switch
        {
            Waveform.Sine => Math.Sin(2 * Math.PI * cycles),
            Waveform.Square => fraction < 0.5 ? 1 : -1,
            Waveform.Sawtooth => 2 * fraction - 1,
            _ => 4 * Math.Abs(fraction - 0.5) - 1,
        };
    }

    private static bool TryNumber(string text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
}
