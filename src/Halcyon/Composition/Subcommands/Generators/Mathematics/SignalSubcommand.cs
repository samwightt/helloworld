using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon signal</c>: synthesises a signal of tones, an offset and noise, one sample per line, to pipe into <c>spectrum</c>, <c>fit</c> or <c>plot</c>.</summary>
internal sealed class SignalSubcommand : OptionsSubcommand<(IReadOnlyList<Tone> Tones, Waveform Shape, int Samples, double Rate, double Offset, double Noise, int Digits, int Seed)>
{
    private const string Tone = "--tone";
    private const string Shape = "--shape";
    private const string Samples = "--samples";
    private const string Rate = "--rate";
    private const string Offset = "--offset";
    private const string Noise = "--noise";
    private const string Digits = "--digits";
    private const string Seed = "--seed";

    private static readonly NamedChoices<Waveform> Shapes = new("shape", ("sine", Waveform.Sine), ("square", Waveform.Square), ("saw", Waveform.Sawtooth), ("triangle", Waveform.Triangle));

    /// <inheritdoc />
    public override string Name => "signal";

    /// <inheritdoc />
    public override string Summary => "Synthesise a signal of tones, offset and noise, one number per line, for spectrum, fit or plot.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon signal {Tone} <freq[:amp[:phase]]>... [{Shape} {Shapes.Usage}] [{Samples} <n>] [{Rate} <hz>] [{Offset} <n>] [{Noise} <n>] [{Digits} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Shape, Samples, Rate, Offset, Noise, Digits, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Tone];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (IReadOnlyList<Tone> Tones, Waveform Shape, int Samples, double Rate, double Offset, double Noise, int Digits, int Seed) options, out string? problem)
    {
        options = default;
        var tones = new List<Tone>();
        foreach (var text in parsed.GetAll(Tone))
        {
            try
            {
                tones.Add(SignalSynthesizer.ParseTone(text));
            }
            catch (FormatException failure)
            {
                problem = failure.Message;
                return false;
            }
        }

        if (tones.Count == 0)
        {
            problem = $"Give at least one {Tone}, such as: {Tone} 5:3 {Tone} 12:1.5";
            return false;
        }

        if (!Shapes.TryResolve(parsed, Shape, Waveform.Sine, out var shape, out problem)
            || !parsed.TryGetBoundedNumber(Samples, 1, SignalSynthesizer.MostSamples, 64, out var samples, out problem)
            || !parsed.TryGetBoundedDouble(Rate, 0.000001, 1e9, 1, out var rate, out problem)
            || !parsed.TryGetBoundedDouble(Offset, -1e9, 1e9, 0, out var offset, out problem)
            || !parsed.TryGetBoundedDouble(Noise, 0, 1e9, 0, out var noise, out problem)
            || !parsed.TryGetBoundedNumber(Digits, 1, 15, 6, out var digits, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (tones, shape, samples, rate, offset, noise, digits, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((IReadOnlyList<Tone> Tones, Waveform Shape, int Samples, double Rate, double Offset, double Noise, int Digits, int Seed) options, SubcommandIo io)
    {
        var signal = SignalSynthesizer.Synthesize(options.Tones, options.Shape, options.Samples, options.Rate, options.Offset, options.Noise, new Random(options.Seed));
        foreach (var value in signal)
        {
            io.Out.WriteLine((Math.Round(value, 12) + 0.0).ToString("G" + options.Digits, CultureInfo.InvariantCulture));
        }

        return ExitCode.Success;
    }
}
