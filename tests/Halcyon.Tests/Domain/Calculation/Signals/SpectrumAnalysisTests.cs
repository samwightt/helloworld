using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Tests.Domain.Calculation.Signals;

public class SpectrumAnalysisTests
{
    private static double[] Tones(int n, params (double Cycles, double Amplitude, double Offset)[] tones) =>
        [.. Enumerable.Range(0, n).Select(t => tones.Sum(tone => tone.Amplitude * Math.Sin(2 * Math.PI * tone.Cycles * t / n + tone.Offset)))];

    [Fact]
    public void ParseSamplesAcceptsSpacesCommasAndLines() => Assert.Equal([1.0, 2.5, -3.0, 4.0, 5.0], SpectrumAnalysis.ParseSamples("1, 2.5\n-3\t4  5"));

    [Fact]
    public void ParseSamplesRefusesNonNumbersAndBadCounts()
    {
        Assert.Throws<FormatException>(() => SpectrumAnalysis.ParseSamples("1 2 3 x"));
        Assert.Throws<ArgumentException>(() => SpectrumAnalysis.ParseSamples("1 2 3"));
        Assert.Throws<ArgumentException>(() => SpectrumAnalysis.ParseSamples(string.Join(' ', Enumerable.Repeat("1", 4097))));
    }

    [Fact]
    public void APureToneAppearsAtItsFrequencyWithItsAmplitude()
    {
        var spectrum = SpectrumAnalysis.Of(Tones(64, (5, 3, 0)), 64, SpectrumWindow.Rectangular);

        var peak = Assert.Single(spectrum.Peaks(5));
        Assert.Equal(5, peak.Frequency, 9);
        Assert.Equal(3, peak.Amplitude, 9);
    }

    [Fact]
    public void ThePhaseOfASineIsMinusAQuarterTurn() => Assert.Equal(-Math.PI / 2, SpectrumAnalysis.Of(Tones(64, (4, 1, 0)), 1, SpectrumWindow.Rectangular).Peaks(1)[0].Phase, 9);

    [Fact]
    public void SeveralTonesAreRankedByAmplitude()
    {
        var peaks = SpectrumAnalysis.Of([.. Tones(128, (5, 3, 0), (12, 1.5, 1)).Select(v => v + 0.5)], 128, SpectrumWindow.Rectangular).Peaks(3);

        Assert.Equal([5.0, 12.0, 0.0], peaks.Select(p => p.Frequency));
        Assert.Equal([3.0, 1.5, 0.5], peaks.Select(p => Math.Round(p.Amplitude, 9)));
    }

    [Fact]
    public void TheSampleRateScalesTheFrequencies()
    {
        var spectrum = SpectrumAnalysis.Of(Tones(100, (10, 1, 0)), 1000, SpectrumWindow.Rectangular);

        Assert.Equal(100, spectrum.Peaks(1)[0].Frequency, 9);
        Assert.Equal(10, spectrum.Resolution, 9);
        Assert.Equal(51, spectrum.Lines.Count);
    }

    [Fact]
    public void AHannWindowKeepsTheAmplitudeOfAWholeCycleTone() =>
        Assert.Equal(2, SpectrumAnalysis.Of(Tones(64, (8, 2, 0)), 64, SpectrumWindow.Hann).Peaks(1)[0].Amplitude, 9);

    [Fact]
    public void AHannWindowReducesLeakageFromAToneBetweenBins()
    {
        var signal = Tones(128, (10.5, 1, 0));
        double Far(SpectrumAnalysis s) => s.Lines.Where(line => line.Frequency is < 5 or > 16).Max(line => line.Amplitude);

        Assert.True(Far(SpectrumAnalysis.Of(signal, 128, SpectrumWindow.Hann)) < Far(SpectrumAnalysis.Of(signal, 128, SpectrumWindow.Rectangular)) / 10);
    }

    [Fact]
    public void AConstantSignalHasOnlyADirectComponent()
    {
        var spectrum = SpectrumAnalysis.Of([.. Enumerable.Repeat(2.0, 16)], 1, SpectrumWindow.Rectangular);

        Assert.Equal(2, spectrum.Lines[0].Amplitude, 9);
        Assert.All(spectrum.Lines.Skip(1), line => Assert.Equal(0, line.Amplitude, 9));
    }

    [Fact]
    public void ASteadyOffsetUnderAWindowIsOnePeakNotTwo()
    {
        var peaks = SpectrumAnalysis.Of([.. Tones(64, (5, 3, 0)).Select(v => v + 0.5)], 64, SpectrumWindow.Hann).Peaks(5);

        Assert.Equal([5.0, 0.0], peaks.Select(p => p.Frequency));
    }

    [Fact]
    public void TheReportHeadsTheListOfPeaks()
    {
        var report = SpectrumAnalysis.Of(Tones(64, (5, 3, 0)), 64, SpectrumWindow.Rectangular).Report(3);

        Assert.Equal("64 samples at 64 Hz, resolution 1 Hz", report[0]);
        Assert.Equal("5 Hz  amplitude 3  phase -1.57", report[1]);
        Assert.Single(report.Skip(1));
    }

    [Fact]
    public void TheChartHasABarPerGroupOfBins()
    {
        var chart = SpectrumAnalysis.Of(Tones(64, (5, 3, 0)), 64, SpectrumWindow.Rectangular).Chart(33, 20);

        Assert.Equal(33, chart.Count);
        Assert.Contains(chart, line => line.Contains(new string('#', 20)) && line.Contains("5 Hz"));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SpectrumAnalysis.Of(Tones(16, (1, 1, 0)), 0, SpectrumWindow.Hann));
        Assert.Throws<ArgumentException>(() => SpectrumAnalysis.Of([1, 2], 1, SpectrumWindow.Hann));
        Assert.Throws<ArgumentOutOfRangeException>(() => SpectrumAnalysis.Of(Tones(16, (1, 1, 0)), 1, SpectrumWindow.Hann).Chart(0, 10));
    }
}
