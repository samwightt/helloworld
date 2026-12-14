using Halcyon.Output.Terminals.Sources;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Failures;

/// <summary>
/// A terminal source failed to open a terminal. Names the source the caller handed in (not the layers
/// wrapped around it) and the kind of failure, so the report of a failed start-up says where the terminal
/// was to come from rather than only what went wrong inside.
/// </summary>
internal sealed class TerminalOpenException : OutputFailure
{
    /// <summary>Creates the exception.</summary>
    /// <param name="source">The source the caller asked to open a terminal.</param>
    /// <param name="cause">What the source threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public TerminalOpenException(ITerminalSource source, Exception cause)
        : base(Wording(source, cause), cause)
    {
        SourceName = TypeNames.Of(source);
    }

    /// <summary>The readable type name of the source that failed.</summary>
    public string SourceName { get; }

    /// <inheritdoc />
    protected override string Doing => "opening a terminal";

    /// <summary>Words the failure.</summary>
    /// <param name="source">The source that failed.</param>
    /// <param name="cause">What it threw.</param>
    /// <returns>"Could not open a terminal from ConsoleTerminalSource (InvalidOperationException): reason".</returns>
    private static string Wording(ITerminalSource source, Exception cause) =>
        $"Could not open a terminal from {TypeNames.Of(Argument.NotNull(source))} ({TypeNames.Of(Argument.NotNull(cause))}): {cause.Message}";
}
