using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon sorting</c>: sorts numbers with bubble, insertion or selection sort and shows each pass with the work done.</summary>
internal sealed class SortingSubcommand : OperandsSubcommand<SortTrace.Algorithm, int>
{
    private static readonly NamedChoices<SortTrace.Algorithm> Algorithms = new(
        "algorithm",
        ("bubble", SortTrace.Algorithm.Bubble),
        ("insertion", SortTrace.Algorithm.Insertion),
        ("selection", SortTrace.Algorithm.Selection));

    private const string Algorithm = "--algorithm";

    /// <inheritdoc />
    public override string Name => "sorting";

    /// <inheritdoc />
    public override string Summary => "Watch bubble, insertion or selection sort work on some numbers, pass by pass.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon sorting <number>... [{Algorithm} bubble|insertion|selection]   (default bubble; negative numbers go after --)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one whole number to sort.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Algorithm];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out SortTrace.Algorithm options, out string? problem)
    {
        if (parsed.Positionals.Count > SortTrace.MostValues)
        {
            options = default;
            problem = $"Give at most {SortTrace.MostValues} numbers.";
            return false;
        }

        return Algorithms.TryResolve(parsed, Algorithm, SortTrace.Algorithm.Bubble, out options, out problem);
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, SortTrace.Algorithm options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out operand))
        {
            return true;
        }

        problem = $"'{text}' is not a whole number.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(SortTrace.Algorithm options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        var result = SortTrace.Sort(options, operands);
        io.Out.WriteLine(string.Join(' ', operands));
        foreach (var pass in result.Passes)
        {
            io.Out.WriteLine($"{string.Join(' ', pass.State)}   ({pass.Note})");
        }

        io.Out.WriteLine(result.Passes.Count == 0 ? "already sorted" : $"sorted: {string.Join(' ', result.Passes[^1].State)}");
        io.Out.WriteLine($"{result.Comparisons} comparisons, {result.Swaps} swaps");
        return ExitCode.Success;
    }
}
