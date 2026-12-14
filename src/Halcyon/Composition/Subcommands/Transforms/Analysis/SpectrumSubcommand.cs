using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon spectrum</c>: finds the frequencies in a series of numbers read from a file or standard input.</summary>
internal sealed class SpectrumSubcommand : TextInputSubcommand<(double Rate, int Top, SpectrumWindow Window, bool Chart)>
{
    private const string Rate = "--rate";
    private const string Top = "--top";
    private const string Window = "--window";
    private const string Chart = "--chart";

    private static readonly NamedChoices<SpectrumWindow> Windows = new("window", ("hann", SpectrumWindow.Hann), ("none", SpectrumWindow.Rectangular));

    /// <inheritdoc />
    public override string Name => "spectrum";

    /// <inheritdoc />
    public override string Summary => "Find the frequencies in a series of numbers (discrete Fourier transform).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon spectrum [<file> | -] [{Rate} <hz>] [{Top} <n>] [{Window} {Windows.Usage}] [{Chart}]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rate, Top, Window];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Chart];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Rate, int Top, SpectrumWindow Window, bool Chart) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Rate, 0.000001, 1e9, 1, out var rate, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 50, 5, out var top, out problem)
            || !Windows.TryResolve(parsed, Window, SpectrumWindow.Hann, out var window, out problem))
        {
            return false;
        }

        options = (rate, top, window, parsed.Has(Chart));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Rate, int Top, SpectrumWindow Window, bool Chart) options, string text, SubcommandIo io)
    {
        try
        {
            var spectrum = SpectrumAnalysis.Of(SpectrumAnalysis.ParseSamples(text), options.Rate, options.Window);
            if (options.Chart)
            {
                foreach (var line in spectrum.Chart(32, 40))
                {
                    io.Out.WriteLine(line);
                }

                return ExitCode.Success;
            }

            io.Out.WriteLine($"{spectrum.Samples} samples at {options.Rate.ToString("G6", CultureInfo.InvariantCulture)} Hz, resolution {spectrum.Resolution.ToString("G4", CultureInfo.InvariantCulture)} Hz");
            foreach (var peak in spectrum.Peaks(options.Top))
            {
                io.Out.WriteLine($"{peak.Frequency.ToString("0.####", CultureInfo.InvariantCulture)} Hz  amplitude {peak.Amplitude.ToString("0.###", CultureInfo.InvariantCulture)}  phase {(Math.Round(peak.Phase, 2) + 0.0).ToString("0.##", CultureInfo.InvariantCulture)}");
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
