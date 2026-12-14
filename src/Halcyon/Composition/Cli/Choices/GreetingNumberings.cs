namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may number lines with <c>--number</c>.</summary>
internal static class GreetingNumberings
{
    /// <summary>The numberings, in the order they are listed in messages.</summary>
    private static readonly NamedTable<LineNumbering> Table = new(
        ("none", LineNumbering.None),
        ("dot", LineNumbering.Dot),
        ("paren", LineNumbering.Paren),
        ("bracket", LineNumbering.Bracket),
        ("roman", LineNumbering.Roman),
        ("letter", LineNumbering.Letter),
        ("hash", LineNumbering.Hash),
        ("colon", LineNumbering.Colon),
        ("upper-roman", LineNumbering.UpperRoman),
        ("upper-letter", LineNumbering.UpperLetter),
        ("padded", LineNumbering.Padded),
        ("dash", LineNumbering.Dash),
        ("slash", LineNumbering.Slash),
        ("arrow", LineNumbering.Arrow),
        ("pipe", LineNumbering.Pipe),
        ("star", LineNumbering.Star),
        ("plus", LineNumbering.Plus),
        ("equals", LineNumbering.EqualsSign),
        ("tilde", LineNumbering.Tilde),
        ("caret", LineNumbering.Caret),
        ("percent", LineNumbering.Percent),
        ("at", LineNumbering.At),
        ("dollar", LineNumbering.Dollar),
        ("bang", LineNumbering.Bang));

    /// <summary>The numbering names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a numbering by name.</summary>
    /// <param name="name">The numbering's name, in any case.</param>
    /// <param name="numbering">The numbering, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a numbering.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out LineNumbering numbering) => Table.TryFind(name, out numbering);
}
