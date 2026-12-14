using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon kruskal</c>: compares any number of groups by rank (Kruskal-Wallis), without assuming normality.</summary>
internal sealed class KruskalSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "kruskal";

    /// <inheritdoc />
    public override string Summary => "Compare groups by rank (Kruskal-Wallis): ANOVA with no normality assumption.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon kruskal [<file> | -] [{Alpha} <0-1>]   (one group of numbers per line, at least two lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Alpha];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out double options, out string? problem) =>
        parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out options, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(double options, string text, SubcommandIo io)
    {
        try
        {
            var r = KruskalWallis.Test(GroupComparison.ParseGroups(text));
            for (var i = 0; i < r.Groups.Count; i++)
            {
                var g = r.Groups[i];
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"group {i + 1}: n={g.Count} median {g.Median:0.###} mean rank {g.MeanRank:0.##}"));
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Kruskal-Wallis: H({r.Degrees}) = {r.H:0.###}, p = {r.PValue:0.####}, epsilon-squared {r.EpsilonSquared:0.###}"));
            io.Out.WriteLine(r.PValue < options
                ? string.Create(CultureInfo.InvariantCulture, $"the groups differ (p < {options})")
                : string.Create(CultureInfo.InvariantCulture, $"no significant difference (p >= {options})"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
