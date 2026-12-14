using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// A subcommand whose positional arguments are a list of operands of one kind (numbers to factor, numbers to convert), each checked before any
/// output is written. Like <see cref="OptionsSubcommand{TOptions}" /> this is a Template Method: the base class owns the steps every such
/// command repeated, in a fixed order, and each subclass supplies only what is particular to it:
/// <list type="number">
/// <item><description>parse the command line against <see cref="ValueOptions" /> and <see cref="FlagOptions" />;</description></item>
/// <item><description>refuse an empty operand list (<see cref="MissingOperands" />);</description></item>
/// <item><description>let the subclass read and validate its options (<see cref="TryReadOptions" />);</description></item>
/// <item><description>turn every operand into a <typeparamref name="TOperand" />, refusing the whole command at the first bad one (<see cref="TryReadOperand" />);</description></item>
/// <item><description>hand the options and the operands to the subclass (<see cref="Execute" />).</description></item>
/// </list>
/// </summary>
/// <typeparam name="TOptions">The validated options a subclass reads from the command line.</typeparam>
/// <typeparam name="TOperand">What each positional argument is turned into.</typeparam>
internal abstract class OperandsSubcommand<TOptions, TOperand> : ISubcommand
{
    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public abstract string Summary { get; }

    /// <inheritdoc />
    public abstract string Usage { get; }

    /// <summary>Gets the message shown when no operand was given.</summary>
    protected abstract string MissingOperands { get; }

    /// <summary>Gets the options that take a value, such as <c>--to</c>.</summary>
    protected virtual IReadOnlyList<string> ValueOptions => [];

    /// <summary>Gets the options that stand alone, such as <c>--bits</c>.</summary>
    protected virtual IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, ValueOptions, FlagOptions, out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, MissingOperands);
        }

        if (!TryReadOptions(parsed, out var options, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var operands = new List<TOperand>();
        foreach (var text in parsed.Positionals)
        {
            if (!TryReadOperand(text, options, out var operand, out problem))
            {
                return SubcommandCatalog.Refuse(this, io, problem!);
            }

            operands.Add(operand);
        }

        return Execute(options, operands, io);
    }

    /// <summary>Reads and validates the options the command line gave.</summary>
    /// <param name="parsed">The parsed command line.</param>
    /// <param name="options">The validated options; only meaningful when this returns <see langword="true" />.</param>
    /// <param name="problem">What is wrong, shown with the usage line; <see langword="null" /> on success.</param>
    /// <returns><see langword="true" /> when the options are acceptable.</returns>
    protected abstract bool TryReadOptions(SubcommandArguments parsed, out TOptions options, out string? problem);

    /// <summary>Turns one positional argument into an operand.</summary>
    /// <param name="text">The argument as typed.</param>
    /// <param name="options">The options <see cref="TryReadOptions" /> accepted.</param>
    /// <param name="operand">The operand; only meaningful when this returns <see langword="true" />.</param>
    /// <param name="problem">What is wrong with the argument; <see langword="null" /> on success.</param>
    /// <returns><see langword="true" /> when the argument is acceptable.</returns>
    protected abstract bool TryReadOperand(string text, TOptions options, out TOperand operand, out string? problem);

    /// <summary>Does the work once every operand has been accepted.</summary>
    /// <param name="options">The options <see cref="TryReadOptions" /> accepted.</param>
    /// <param name="operands">The operands, in the order typed.</param>
    /// <param name="io">Where to write the result.</param>
    /// <returns>The exit code of the command.</returns>
    protected abstract ExitCode Execute(TOptions options, IReadOnlyList<TOperand> operands, SubcommandIo io);
}
