using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon lp</c>: solves a linear program (maximise or minimise a weighted sum under linear constraints) read from a file or standard input.</summary>
internal sealed class LpSubcommand : TextInputSubcommand<bool>
{
    /// <inheritdoc />
    public override string Name => "lp";

    /// <inheritdoc />
    public override string Summary => "Solve a linear program: maximise or minimise a weighted sum under linear constraints (simplex method).";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon lp [<file> | -]   (first line 'max|min w1 w2 ...', then 'a1 a2 ... <=|>=|= limit' per constraint; variables are >= 0)";

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = false;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var program = LinearProgram.Parse(text);
            var solution = program.Solve();
            switch (solution.Outcome)
            {
                case LinearOutcome.Infeasible:
                    io.Error.WriteLine("halcyon lp: infeasible: no values satisfy every constraint.");
                    return ExitCode.Failure;
                case LinearOutcome.Unbounded:
                    io.Error.WriteLine($"halcyon lp: unbounded: the objective can be made {(program.Maximize ? "larger" : "smaller")} without limit.");
                    return ExitCode.Failure;
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{(program.Maximize ? "maximum" : "minimum")} {solution.Objective:0.######}"));
            for (var i = 0; i < solution.Values.Count; i++)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"x{i + 1} = {solution.Values[i]:0.######}"));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
