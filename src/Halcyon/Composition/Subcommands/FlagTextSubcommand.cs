using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// A <see cref="TextInputSubcommand{TOptions}" /> whose only option is one stand-alone flag (<c>--decode</c>, <c>--quiet</c>, <c>--bits</c>), so
/// a subclass names the flag and receives whether it was given, instead of repeating the same option-reading boilerplate.
/// </summary>
internal abstract class FlagTextSubcommand : TextInputSubcommand<bool>
{
    /// <summary>Gets the flag the command accepts, such as <c>--decode</c>.</summary>
    protected abstract string Flag { get; }

    /// <inheritdoc />
    protected sealed override IReadOnlyList<string> FlagOptions => [Flag];

    /// <inheritdoc />
    protected sealed override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Flag);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected sealed override ExitCode Execute(bool options, string text, SubcommandIo io) => Execute(text, options, io);

    /// <summary>Does the work on the text that was read.</summary>
    /// <param name="text">The whole input.</param>
    /// <param name="flag">Whether <see cref="Flag" /> was given.</param>
    /// <param name="io">Where to write the result and any failure.</param>
    /// <returns><see cref="ExitCode.Success" />, or the exit code for a failure the subclass reported itself.</returns>
    protected abstract ExitCode Execute(string text, bool flag, SubcommandIo io);
}
