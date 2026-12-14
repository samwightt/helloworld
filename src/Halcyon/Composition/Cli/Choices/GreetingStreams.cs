namespace Halcyon.Composition.Cli.Choices;

/// <summary>The standard streams a user may send the greetings to with <c>--stream</c>, each saying whether it is the error stream.</summary>
internal static class GreetingStreams
{
    /// <summary>The streams, in the order they are listed in messages.</summary>
    private static readonly NamedTable<bool> Table = new(("stdout", false), ("stderr", true));

    /// <summary>The stream names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds whether a stream name stands for the error stream.</summary>
    /// <param name="name">The stream name, in any case.</param>
    /// <param name="error">Whether it is the error stream, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a stream.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out bool error) => Table.TryFind(name, out error);
}
