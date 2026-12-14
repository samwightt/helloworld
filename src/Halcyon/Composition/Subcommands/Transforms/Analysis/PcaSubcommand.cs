using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon pca</c>: finds the directions along which a table of numbers varies most (principal component analysis).</summary>
internal sealed class PcaSubcommand : TextInputSubcommand<(bool Standardise, int Scores)>
{
    private const string Standardise = "--standardise";
    private const string Scores = "--scores";

    /// <inheritdoc />
    public override string Name => "pca";

    /// <inheritdoc />
    public override string Summary => "Principal component analysis: the directions along which a table of numbers varies most.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon pca [<file> | -] [{Standardise}] [{Scores} <n>]   (one row of numbers per line, optional header of names)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Scores];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Standardise];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Standardise, int Scores) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Scores, 0, PrincipalComponents.MostColumns, 0, out var scores, out problem))
        {
            return false;
        }

        options = (parsed.Has(Standardise), scores);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Standardise, int Scores) options, string text, SubcommandIo io)
    {
        try
        {
            var analysis = PrincipalComponents.Analyse(text, options.Standardise);
            var bars = analysis.Components.Select((component, i) => new DataPoint($"PC{i + 1}", Math.Round(component.Share * 100, 1))).ToList();
            io.Out.WriteLine(TextChart.Bars(bars, 40, '#'));
            io.Out.WriteLine("percent of the variance along each component");
            for (var i = 0; i < analysis.Components.Count; i++)
            {
                var loadings = analysis.Columns.Select((name, j) => string.Create(CultureInfo.InvariantCulture, $"{analysis.Components[i].Loadings[j],6:0.000} {name}"));
                io.Out.WriteLine($"PC{i + 1}: {string.Join("  ", loadings)}");
            }

            if (options.Scores > 0)
            {
                if (options.Scores > analysis.Components.Count)
                {
                    return SubcommandCatalog.Refuse(this, io, $"{Scores} can be at most {analysis.Components.Count} for {analysis.Components.Count} columns.");
                }

                foreach (var row in analysis.Scores(options.Scores))
                {
                    io.Out.WriteLine(string.Join(' ', row.Select(value => value.ToString("0.000", CultureInfo.InvariantCulture))));
                }
            }

            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
