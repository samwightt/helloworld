using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Subcommands;

/// <summary>A <see cref="TextInputSubcommand{TOptions}" /> with no options at all: it just works on the text it reads.</summary>
internal abstract class PlainTextSubcommand : TextInputSubcommand<bool>
{
    /// <inheritdoc />
    protected sealed override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = false;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected sealed override ExitCode Execute(bool options, string text, SubcommandIo io) => Execute(text, io);

    /// <summary>Does the work on the text that was read.</summary>
    /// <param name="text">The whole input.</param>
    /// <param name="io">Where to write the result and any failure.</param>
    /// <returns><see cref="ExitCode.Success" />, or the exit code for a failure the subclass reported itself.</returns>
    protected abstract ExitCode Execute(string text, SubcommandIo io);
}
