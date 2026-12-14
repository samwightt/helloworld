namespace Halcyon.Composition.Cli.Choices;

/// <summary>The kinds of line a user may pick with <c>--format</c>.</summary>
internal static class GreetingFormats
{
    /// <summary>The formats, in the order they are listed in messages.</summary>
    private static readonly NamedTable<LineFormat> Table = new(("text", LineFormat.Text), ("json", LineFormat.Json), ("csv", LineFormat.Csv), ("xml", LineFormat.Xml), ("html", LineFormat.Html), ("yaml", LineFormat.Yaml));

    /// <summary>The format names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a format by name.</summary>
    /// <param name="name">The format's name, in any case.</param>
    /// <param name="format">The format, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a format.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out LineFormat format) => Table.TryFind(name, out format);
}
