using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon autocorrelate</c>: correlates a series of numbers with itself at each lag to reveal its period.</summary>
internal sealed class AutocorrelateSubcommand : TextInputSubcommand<(int? MaxLag, bool Chart)>
{
    private const string MaxLag = "--max-lag";
    private const string Chart = "--chart";

    /// <inheritdoc />
    public override string Name => "autocorrelate";

    /// <inheritdoc />
    public override string Summary => "Correlate a series of numbers with itself at each lag to find its period.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon autocorrelate [<file> | -] [{MaxLag} <n>] [{Chart}]   (numbers separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [MaxLag];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Chart];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int? MaxLag, bool Chart) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetNumber(MaxLag, out var maxLag, out problem) || maxLag is < 1)
        {
            problem ??= $"{MaxLag} must be at least 1.";
            return false;
        }

        options = (maxLag, parsed.Has(Chart));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int? MaxLag, bool Chart) options, string text, SubcommandIo io)
    {
        try
        {
            var values = SeriesFilter.Parse(text);
            var lag = options.MaxLag ?? Math.Max(1, values.Count / 2);
            if (lag > values.Count - 1)
            {
                return SubcommandCatalog.Refuse(this, io, $"{MaxLag} can be at most {values.Count - 1} for {values.Count} values.");
            }

            var result = Autocorrelation.Of(values, lag);
            if (options.Chart)
            {
                foreach (var line in result.Chart())
                {
                    io.Out.WriteLine(line);
                }
            }

            io.Out.WriteLine(result.Period is { } period ? $"period: {period} samples (correlation {result.Coefficients[period]:0.000})" : "no period found");
            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon autocorrelate: {failure.Message}");
            return ExitCode.Failure;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
