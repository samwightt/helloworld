using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon ttest</c>: Student's t-test of one sample against a value, or of two samples (independent or paired), with a confidence interval.</summary>
internal sealed class TtestSubcommand : TextInputSubcommand<(TTestKind Kind, double Mu, double Confidence)>
{
    private const string Mu = "--mu";
    private const string Confidence = "--confidence";
    private const string Paired = "--paired";
    private const string Pooled = "--pooled";

    /// <inheritdoc />
    public override string Name => "ttest";

    /// <inheritdoc />
    public override string Summary => "Test one sample's mean against a value, or compare two samples' means, with a confidence interval.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ttest [<file> | -] [{Mu} <value>] [{Paired} | {Pooled}] [{Confidence} <0-1>]   (one sample per line: one line with {Mu}, otherwise two)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Mu, Confidence];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Paired, Pooled];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (TTestKind Kind, double Mu, double Confidence) options, out string? problem)
    {
        options = default;
        if (parsed.Has(Paired) && parsed.Has(Pooled))
        {
            problem = $"{Paired} and {Pooled} cannot be combined.";
            return false;
        }

        if (!parsed.TryGetBoundedDouble(Confidence, 0.01, 0.9999, 0.95, out var confidence, out problem)
            || !parsed.TryGetBoundedDouble(Mu, -1e12, 1e12, double.NaN, out var mu, out problem))
        {
            return false;
        }

        if (!double.IsNaN(mu) && (parsed.Has(Paired) || parsed.Has(Pooled)))
        {
            problem = $"{Mu} compares one sample with a value, so it cannot be combined with {Paired} or {Pooled}.";
            return false;
        }

        var kind = !double.IsNaN(mu) ? TTestKind.OneSample : parsed.Has(Paired) ? TTestKind.Paired : parsed.Has(Pooled) ? TTestKind.Pooled : TTestKind.Welch;
        options = (kind, double.IsNaN(mu) ? 0 : mu, confidence);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((TTestKind Kind, double Mu, double Confidence) options, string text, SubcommandIo io)
    {
        try
        {
            var r = TTest.Run(TTest.Parse(text), options.Kind, options.Mu, options.Confidence);
            var what = options.Kind switch
            {
                TTestKind.OneSample => $"one-sample t-test against {options.Mu.ToString("0.###", CultureInfo.InvariantCulture)}",
                TTestKind.Paired => "paired t-test",
                TTestKind.Pooled => "Student's t-test (equal variances)",
                _ => "Welch's t-test",
            };
            io.Out.WriteLine(what);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"difference {r.Difference:0.####} (standard error {r.StandardError:0.####})"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"t({r.Degrees:0.##}) = {r.T:0.###}, p = {r.PValue:0.####}"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Confidence * 100:0.##}% confidence interval {r.Low:0.####} to {r.High:0.####}; Cohen's d {r.EffectSize:0.###}"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
