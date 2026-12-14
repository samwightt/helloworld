namespace Halcyon.Composition.Subcommands;

/// <summary>Where a subcommand's text comes from: a file named on the command line, or standard input for <c>-</c>. One place for the rule, so every subcommand reads input the same way.</summary>
internal static class SubcommandInput
{
    /// <summary>The name that stands for standard input.</summary>
    public const string Standard = "-";

    /// <summary>Reads all of a source.</summary>
    /// <param name="io">Gives the standard input and opens files.</param>
    /// <param name="source">A file path, or <see cref="Standard"/>.</param>
    /// <returns>The whole text.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="IOException">The file cannot be read (also <see cref="UnauthorizedAccessException"/>, <see cref="ArgumentException"/> and <see cref="NotSupportedException"/> for a bad path).</exception>
    public static string Read(SubcommandIo io, string source)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(source);
        using var reader = source == Standard ? null : io.Context.OpenInputFile(source);
        return (reader ?? io.Context.Input).ReadToEnd();
    }

    /// <summary>Whether an exception from <see cref="Read"/> means the source could not be read (as opposed to a bug).</summary>
    /// <param name="failure">The exception.</param>
    /// <returns><see langword="true"/> for the file errors <see cref="Read"/> documents.</returns>
    public static bool IsUnreadable(Exception failure) =>
        failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;
}
