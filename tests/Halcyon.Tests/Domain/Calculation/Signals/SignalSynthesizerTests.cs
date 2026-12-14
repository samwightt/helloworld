using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class SignalSynthesizerTests
{
    private static IReadOnlyList<double> Make(Tone[] tones, Waveform shape = Waveform.Sine, int samples = 8, double rate = 8, double offset = 0, double noise = 0, int seed = 1) =>
        SignalSynthesizer.Synthesize(tones, shape, samples, rate, offset, noise, new Random(seed));

    [Theory]
    [InlineData("5", 5, 1, 0)]
    [InlineData("5:3", 5, 3, 0)]
    [InlineData("0.5:2:0.25", 0.5, 2, 0.25)]
    [InlineData("-1:-2", -1, -2, 0)]
    public void ParseToneReadsFrequencyAmplitudeAndPhase(string text, double frequency, double amplitude, double phase) =>
        Assert.Equal(new Tone(frequency, amplitude, phase), SignalSynthesizer.ParseTone(text));

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("1:b")]
    [InlineData("1:2:c")]
    [InlineData("1:2:3:4")]
    [InlineData("1:∞")]
    public void ParseToneRefusesBadTones(string text) => Assert.Throws<FormatException>(() => SignalSynthesizer.ParseTone(text));

    [Fact]
    public void ASineHasTheRightValues()
    {
        var signal = Make([new Tone(1, 2, 0)]);

        Assert.Equal(0, signal[0], 12);
        Assert.Equal(2, signal[2], 12);
        Assert.Equal(-2, signal[6], 12);
    }

    [Fact]
    public void PhaseShiftsAndOffsetRaises()
    {
        var signal = Make([new Tone(1, 1, 0.25)], offset: 10);

        Assert.Equal(11, signal[0], 12);
    }

    [Fact]
    public void TonesAdd() => Assert.Equal(3, Make([new Tone(1, 1, 0.25), new Tone(2, 2, 0.25)])[0], 12);

    [Fact]
    public void ASquareWaveIsPlusAndMinusOne() => Assert.Equal([1.0, 1.0, -1.0, -1.0], Make([new Tone(1, 1, 0)], Waveform.Square, 4, 4));

    [Fact]
    public void ASawtoothRisesFromMinusOne() => Assert.Equal([-1.0, -0.5, 0.0, 0.5], Make([new Tone(1, 1, 0)], Waveform.Sawtooth, 4, 4));

    [Fact]
    public void ATriangleFallsThenRises() => Assert.Equal([1.0, 0.0, -1.0, 0.0], Make([new Tone(1, 1, 0)], Waveform.Triangle, 4, 4));

    [Fact]
    public void NoiseStaysWithinItsAmplitudeAndFollowsTheSeed()
    {
        var noisy = Make([new Tone(1, 0, 0)], samples: 500, noise: 0.5, seed: 4);

        Assert.All(noisy, v => Assert.InRange(v, -0.5, 0.5));
        Assert.Contains(noisy, v => Math.Abs(v) > 0.3);
        Assert.Equal(noisy, Make([new Tone(1, 0, 0)], samples: 500, noise: 0.5, seed: 4));
        Assert.NotEqual(noisy, Make([new Tone(1, 0, 0)], samples: 500, noise: 0.5, seed: 5));
    }

    [Fact]
    public void ASynthesisedToneIsRecoveredBySpectrumAnalysis()
    {
        var signal = Make([new Tone(7, 2.5, 0), new Tone(20, 1, 0)], samples: 128, rate: 128);

        var peaks = SpectrumAnalysis.Of(signal, 128, SpectrumWindow.Rectangular).Peaks(2);

        Assert.Equal([7.0, 20.0], peaks.Select(p => p.Frequency));
        Assert.Equal([2.5, 1.0], peaks.Select(p => Math.Round(p.Amplitude, 9)));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentException>(() => Make([]));
        Assert.Throws<ArgumentException>(() => Make([new Tone(double.NaN, 1, 0)]));
        Assert.Throws<ArgumentException>(() => Make([new Tone(1, 1, 0)], offset: double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make([new Tone(1, 1, 0)], samples: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make([new Tone(1, 1, 0)], rate: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Make([new Tone(1, 1, 0)], noise: -1));
    }
}
