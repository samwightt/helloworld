using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon hull</c>: finds the convex hull of points, with its area and perimeter, and can plot it.</summary>
internal sealed class HullSubcommand : OperandsSubcommand<bool, ConvexHull.Point>
{
    private const string Plot = "--plot";

    /// <inheritdoc />
    public override string Name => "hull";

    /// <inheritdoc />
    public override string Summary => "Find the convex hull of points, with its area and perimeter, and plot it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon hull <x:y>... [{Plot}]   (whole numbers; negative ones go after --)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one point, written x:y.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Plot];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Plot);
        problem = parsed.Positionals.Count > ConvexHull.MostPoints ? $"Give at most {ConvexHull.MostPoints} points." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out ConvexHull.Point operand, out string? problem)
    {
        problem = null;
        try
        {
            operand = ConvexHull.Parse(text);
            return true;
        }
        catch (FormatException failure)
        {
            operand = default;
            problem = failure.Message;
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, IReadOnlyList<ConvexHull.Point> operands, SubcommandIo io)
    {
        var corners = ConvexHull.Hull(operands);
        IReadOnlyList<string>? plot = null;
        if (options)
        {
            try
            {
                plot = ConvexHull.Plot(operands, corners);
            }
            catch (ArgumentException failure)
            {
                return SubcommandCatalog.Refuse(this, io, failure.Message);
            }
        }

        io.Out.WriteLine($"hull {string.Join(' ', corners.Select(point => $"{point.X}:{point.Y}"))} ({corners.Count} {(corners.Count == 1 ? "corner" : "corners")})");
        io.Out.WriteLine($"area {ConvexHull.Area(corners).ToString("0.##", CultureInfo.InvariantCulture)}, perimeter {ConvexHull.Perimeter(corners).ToString("0.###", CultureInfo.InvariantCulture)}");
        foreach (var line in plot ?? [])
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
