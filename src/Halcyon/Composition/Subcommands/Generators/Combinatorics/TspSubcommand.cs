using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon tsp</c>: finds a short tour through named points, the travelling salesman problem.</summary>
internal sealed class TspSubcommand : OperandsSubcommand<bool, TravellingSalesman.Point>
{
    private const string Open = "--open";

    /// <inheritdoc />
    public override string Name => "tsp";

    /// <inheritdoc />
    public override string Summary => "Find a short tour through named points (the travelling salesman problem).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon tsp <name:x:y>... [{Open}]   (starts at the first point; returns to it unless {Open})";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one point, written name:x:y.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Open];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = !parsed.Has(Open);
        problem = parsed.Positionals.Count > TravellingSalesman.MostPoints ? $"Give at most {TravellingSalesman.MostPoints} points." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, bool options, out TravellingSalesman.Point operand, out string? problem)
    {
        problem = null;
        try
        {
            operand = TravellingSalesman.Parse(text);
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
    protected override ExitCode Execute(bool options, IReadOnlyList<TravellingSalesman.Point> operands, SubcommandIo io)
    {
        var tour = TravellingSalesman.Solve(operands, options);
        var names = tour.Order.Select(point => point.Name).ToList();
        io.Out.WriteLine(string.Join(" -> ", options && names.Count > 1 ? [.. names, names[0]] : names));
        io.Out.WriteLine($"length {tour.Length.ToString("0.###", CultureInfo.InvariantCulture)} ({(tour.Exact ? "shortest possible" : "good but not proven shortest")})");
        return ExitCode.Success;
    }
}
