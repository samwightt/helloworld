using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// A subcommand that reads no input of its own and is driven entirely by its options (the generators). Like
/// <see cref="TextInputSubcommand{TOptions}" /> this is a Template Method: the base class owns the steps every such command repeated, in a
/// fixed order, and each subclass supplies only what is particular to it:
/// <list type="number">
/// <item><description>parse the command line against <see cref="ValueOptions" />, <see cref="FlagOptions" /> and <see cref="RepeatableOptions" />;</description></item>
/// <item><description>refuse any positional argument;</description></item>
/// <item><description>let the subclass read and validate its options (<see cref="TryReadOptions" />);</description></item>
/// <item><description>hand the validated options to the subclass (<see cref="Execute" />).</description></item>
/// </list>
/// </summary>
/// <typeparam name="TOptions">The validated options a subclass reads from the command line and needs to do its work.</typeparam>
internal abstract class OptionsSubcommand<TOptions> : ISubcommand
{
    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public abstract string Summary { get; }

    /// <inheritdoc />
    public abstract string Usage { get; }

    /// <summary>Gets the options that take a value, such as <c>--width</c>.</summary>
    protected virtual IReadOnlyList<string> ValueOptions => [];

    /// <summary>Gets the options that stand alone, such as <c>--upper</c>.</summary>
    protected virtual IReadOnlyList<string> FlagOptions => [];

    /// <summary>Gets the options that take a value and may be repeated, such as <c>--rule</c>.</summary>
    protected virtual IReadOnlyList<string> RepeatableOptions => [];

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, ValueOptions, FlagOptions, RepeatableOptions, out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        return TryReadOptions(parsed, out var options, out problem) ? Execute(options, io) : SubcommandCatalog.Refuse(this, io, problem!);
    }

    /// <summary>Reads and validates the options the command line gave.</summary>
    /// <param name="parsed">The parsed command line.</param>
    /// <param name="options">The validated options; only meaningful when this returns <see langword="true" />.</param>
    /// <param name="problem">What is wrong, shown with the usage line; <see langword="null" /> on success.</param>
    /// <returns><see langword="true" /> when the options are acceptable.</returns>
    protected abstract bool TryReadOptions(SubcommandArguments parsed, out TOptions options, out string? problem);

    /// <summary>Does the work.</summary>
    /// <param name="options">The options <see cref="TryReadOptions" /> accepted.</param>
    /// <param name="io">Where to write the result and any failure.</param>
    /// <returns><see cref="ExitCode.Success" />, or the exit code for a failure the subclass reported itself.</returns>
    protected abstract ExitCode Execute(TOptions options, SubcommandIo io);
}
