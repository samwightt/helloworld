using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon matrix</c>: does exact linear algebra on a matrix written as rows of numbers: determinant, inverse, transpose, rank, reduced
/// row echelon form, or an integer power; entries may be whole numbers, decimals or ratios and results stay exact fractions.
/// </summary>
internal sealed class MatrixSubcommand : TextInputSubcommand<(string Operation, int Power)>
{
    private const string Op = "--op";
    private const string Power = "--power";

    private static readonly NamedChoices<string> Operations = NamedChoices.Of("operation", "det", "inverse", "transpose", "rank", "rref", "power", "show");

    /// <inheritdoc />
    public override string Name => "matrix";

    /// <inheritdoc />
    public override string Summary => "Exact matrix algebra: determinant, inverse, transpose, rank, rref, powers.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon matrix [<file> | -] [{Op} {Operations.Usage}] [{Power} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Op, Power];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Operation, int Power) options, out string? problem)
    {
        options = default;
        if (!Operations.TryResolve(parsed, Op, "show", out var operation, out problem)
            || !parsed.TryGetBoundedNumber(Power, 0, 64, 2, out var power, out problem))
        {
            return false;
        }

        options = (operation, power);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Operation, int Power) options, string text, SubcommandIo io)
    {
        try
        {
            var matrix = Matrix.Parse(text);
            switch (options.Operation)
            {
                case "det":
                    io.Out.WriteLine(matrix.Determinant());
                    break;
                case "rank":
                    io.Out.WriteLine(matrix.ReducedRowEchelon().Rank);
                    break;
                case "rref":
                    Print(matrix.ReducedRowEchelon().Reduced, io);
                    break;
                case "inverse":
                    Print(matrix.Inverse(), io);
                    break;
                case "transpose":
                    Print(matrix.Transpose(), io);
                    break;
                case "power":
                    Print(matrix.Power(options.Power), io);
                    break;
                default:
                    Print(matrix, io);
                    break;
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException)
        {
            io.Error.WriteLine($"halcyon matrix: {failure.Message}");
            return ExitCode.Failure;
        }
    }

    private static void Print(Matrix matrix, SubcommandIo io)
    {
        foreach (var row in matrix.Render())
        {
            io.Out.WriteLine(row);
        }
    }
}
