using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon cfrac</c>: continued fractions, convergents and Egyptian fractions of rationals and square roots.</summary>
internal sealed class CfracSubcommand : OperandsSubcommand<(bool Root, bool Egyptian, int Terms), Fraction>
{
    private const string Root = "--sqrt";
    private const string Egyptian = "--egyptian";
    private const string Terms = "--terms";

    /// <inheritdoc />
    public override string Name => "cfrac";

    /// <inheritdoc />
    public override string Summary => "Continued fractions, convergents and Egyptian fractions of rationals and square roots.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon cfrac <number|a/b>... [{Root}] [{Egyptian}] [{Terms} <n>]   (default 12 convergents)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number such as 3.14159, 415/93 or (with --sqrt) 2.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Terms];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Root, Egyptian];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Root, bool Egyptian, int Terms) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Terms, 1, 100, 12, out var terms, out problem))
        {
            return false;
        }

        options = (parsed.Has(Root), parsed.Has(Egyptian), terms);
        if (options.Root && options.Egyptian)
        {
            problem = $"{Root} and {Egyptian} cannot be used together.";
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (bool Root, bool Egyptian, int Terms) options, out Fraction operand, out string? problem)
    {
        operand = Fraction.Zero;
        problem = null;
        try
        {
            operand = Fraction.Parse(text);
        }
        catch (FormatException error)
        {
            problem = error.Message;
            return false;
        }

        if (options.Root && (operand.Denominator != 1 || operand.Numerator < 1 || operand.Numerator > 1_000_000_000_000))
        {
            problem = $"'{text}' is not a whole number from 1 to 10^12, which {Root} needs.";
        }
        else if (options.Egyptian && operand.Numerator.Sign <= 0)
        {
            problem = $"'{text}' is not positive, which {Egyptian} needs.";
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Root, bool Egyptian, int Terms) options, IReadOnlyList<Fraction> operands, SubcommandIo io)
    {
        foreach (var operand in operands)
        {
            if (options.Egyptian)
            {
                WriteEgyptian(operand, io);
            }
            else if (options.Root)
            {
                WriteRoot(operand.Numerator, options.Terms, io);
            }
            else
            {
                WriteRational(operand, options.Terms, io);
            }
        }

        return ExitCode.Success;
    }

    private static void WriteRational(Fraction value, int count, SubcommandIo io)
    {
        var terms = ContinuedFraction.Expand(value);
        io.Out.WriteLine($"{value} = {Bracket(terms, [])}");
        WriteConvergents(terms, count, io);
    }

    private static void WriteRoot(BigInteger n, int count, SubcommandIo io)
    {
        var (leading, period) = ContinuedFraction.SquareRoot(n);
        io.Out.WriteLine($"√{n} = {Bracket([leading], period)}");
        var expanded = new List<BigInteger> { leading };
        while (expanded.Count < count && period.Count > 0)
        {
            expanded.Add(period[(expanded.Count - 1) % period.Count]);
        }

        WriteConvergents(expanded, count, io);
    }

    private static void WriteConvergents(IReadOnlyList<BigInteger> terms, int count, SubcommandIo io)
    {
        var convergents = ContinuedFraction.Convergents(terms);
        foreach (var convergent in convergents.Take(count))
        {
            io.Out.WriteLine($"  {convergent}");
        }
    }

    private static void WriteEgyptian(Fraction value, SubcommandIo io)
    {
        var (whole, denominators, truncated) = EgyptianFraction.Decompose(value);
        var parts = new List<string>();
        if (!whole.IsZero)
        {
            parts.Add(whole.ToString());
        }

        parts.AddRange(denominators.Select(denominator => $"1/{denominator}"));
        io.Out.WriteLine($"{value} = {string.Join(" + ", parts)}{(truncated ? " + …" : string.Empty)}");
    }

    private static string Bracket(IReadOnlyList<BigInteger> head, IReadOnlyList<BigInteger> period)
    {
        var tail = head.Skip(1).Select(term => term.ToString()).ToList();
        if (period.Count > 0)
        {
            tail.Add($"({string.Join(", ", period)})");
        }

        return tail.Count == 0 ? $"[{head[0]}]" : $"[{head[0]}; {string.Join(", ", tail)}]";
    }
}
