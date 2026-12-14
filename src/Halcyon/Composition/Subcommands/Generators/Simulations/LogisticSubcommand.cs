using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon logistic</c>: draws the bifurcation diagram of the logistic map, or reports the period at one growth rate.</summary>
internal sealed class LogisticSubcommand : OptionsSubcommand<(double From, double To, int Width, int Height, int Settle, int Record, double? Rate)>
{
    private const string From = "--from";
    private const string To = "--to";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Settle = "--settle";
    private const string Record = "--record";
    private const string Rate = "--rate";

    /// <inheritdoc />
    public override string Name => "logistic";

    /// <inheritdoc />
    public override string Summary => "Draw the logistic map's bifurcation diagram, where order doubles into chaos, or find its period at one rate.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon logistic [{From} <0-4>] [{To} <0-4>] [{Width} <n>] [{Height} <n>] [{Settle} <n>] [{Record} <n>] [{Rate} <0-4>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, To, Width, Height, Settle, Record, Rate];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double From, double To, int Width, int Height, int Settle, int Record, double? Rate) options, out string? problem)
    {
        options = default;
        double? rate = null;
        if (!parsed.TryGetBoundedDouble(From, 0, BifurcationDiagram.MostRate, 2.5, out var from, out problem)
            || !parsed.TryGetBoundedDouble(To, 0, BifurcationDiagram.MostRate, BifurcationDiagram.MostRate, out var to, out problem)
            || !parsed.TryGetBoundedNumber(Width, BifurcationDiagram.LeastSide, BifurcationDiagram.MostSide, 78, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, BifurcationDiagram.LeastSide, BifurcationDiagram.MostSide, 28, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Settle, 0, BifurcationDiagram.MostIterations, 500, out var settle, out problem)
            || !parsed.TryGetBoundedNumber(Record, 1, BifurcationDiagram.MostIterations, 400, out var record, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Rate, out _))
        {
            if (!parsed.TryGetBoundedDouble(Rate, 0, BifurcationDiagram.MostRate, 0, out var single, out problem))
            {
                return false;
            }

            rate = single;
        }

        if (rate is null && to <= from)
        {
            problem = $"{To} must be greater than {From}.";
            return false;
        }

        options = (from, to, width, height, settle, record, rate);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double From, double To, int Width, int Height, int Settle, int Record, double? Rate) options, SubcommandIo io)
    {
        if (options.Rate is { } rate)
        {
            var period = BifurcationDiagram.Period(rate);
            io.Out.WriteLine(period == 0
                ? $"r = {rate.ToString("G6", CultureInfo.InvariantCulture)}: no short cycle (chaotic or a very long period)"
                : $"r = {rate.ToString("G6", CultureInfo.InvariantCulture)}: period {period}");
            return ExitCode.Success;
        }

        var diagram = BifurcationDiagram.Compute(options.From, options.To, options.Width, options.Height, options.Settle, options.Record);
        foreach (var line in diagram.Render())
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine($"r from {options.From.ToString("G6", CultureInfo.InvariantCulture)} to {options.To.ToString("G6", CultureInfo.InvariantCulture)}, population 1 (top) to 0");
        return ExitCode.Success;
    }
}
