namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may stamp the time on every line with <c>--timestamp</c>, each a .NET date-time format.</summary>
internal static class GreetingTimestamps
{
    /// <summary>The timestamps and their formats, in the order they are listed in messages.</summary>
    private static readonly NamedTable<string> Table = new(
        ("time", "HH:mm"),
        ("seconds", "HH:mm:ss"),
        ("date", "yyyy-MM-dd"),
        ("datetime", "yyyy-MM-dd HH:mm"),
        ("iso", "yyyy-MM-dd'T'HH:mm:ss"),
        ("long", "dddd d MMMM yyyy, HH:mm"));

    /// <summary>The timestamp names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the date-time format a timestamp name stands for.</summary>
    /// <param name="name">The timestamp name, in any case.</param>
    /// <param name="format">The date-time format, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a timestamp.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out string format) => Table.TryFind(name, out format!);
}
