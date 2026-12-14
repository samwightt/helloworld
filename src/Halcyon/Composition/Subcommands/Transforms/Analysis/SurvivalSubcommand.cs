using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon survival</c>: estimates a Kaplan–Meier survival curve from <c>time [event]</c> lines, allowing for censored observations.</summary>
internal sealed class SurvivalSubcommand : TextInputSubcommand<bool>
{
    private const string Chart = "--chart";

    /// <inheritdoc />
    public override string Name => "survival";

    /// <inheritdoc />
    public override string Summary => "Estimate a Kaplan-Meier survival curve from times, some of them censored.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon survival [<file> | -] [{Chart}]   (one 'time [1|0]' per line; 0 marks a censored subject)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Chart];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Chart);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var observations = KaplanMeier.Parse(text);
            var steps = KaplanMeier.Estimate(observations);
            if (steps.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, "No event happened, so there is no curve to estimate.");
            }

            io.Out.WriteLine("time  at risk  events  survival  95% interval");
            foreach (var step in steps)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{step.Time,4:0.##}  {step.AtRisk,7}  {step.Events,6}  {step.Survival,8:0.000}  {step.Low:0.000} to {step.High:0.000}"));
            }

            if (options)
            {
                io.Out.WriteLine(TextChart.Bars(steps.Select(s => new DataPoint($"t={s.Time:0.##}", Math.Round(s.Survival * 100, 1))).ToList(), 40, '#'));
            }

            var median = KaplanMeier.Median(steps);
            io.Out.WriteLine(median is { } m ? string.Create(CultureInfo.InvariantCulture, $"median survival: {m:0.##}") : "median survival: not reached");
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
