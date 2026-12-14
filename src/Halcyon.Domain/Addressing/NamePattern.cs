namespace Halcyon.Domain.Addressing;

/// <summary>
/// Picks out people by name: a plain name matches that person, ignoring case, and a pattern may use
/// <c>*</c> for any run of characters (including none) and <c>?</c> for exactly one. <c>A*</c> matches
/// everyone whose name starts with A, <c>*son</c> everyone whose name ends in son. This is what the
/// per-person options (<c>--language-for</c>, <c>--case-for</c> and the like) match names against.
/// </summary>
internal sealed class NamePattern
{
    /// <summary>The pattern, trimmed.</summary>
    private readonly string text;

    /// <summary>Creates a pattern.</summary>
    /// <param name="text">The name or pattern; surrounding space is ignored.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is blank.</exception>
    public NamePattern(string text)
    {
        this.text = Argument.NotNull(text, typeof(NamePattern)).Trim();
        if (this.text.Length == 0)
        {
            throw new ArgumentException("A name pattern cannot be blank.", nameof(text));
        }
    }

    /// <summary>Whether the pattern uses a wildcard, so it may match several people.</summary>
    public bool IsWildcard => text.AsSpan().IndexOfAny('*', '?') >= 0;

    /// <summary>Tells whether a name is picked out by the pattern.</summary>
    /// <param name="name">The name to test; surrounding space is ignored.</param>
    /// <returns><see langword="true"/> when the whole name matches, ignoring case.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public bool IsMatch(string name) => Matches(text, 0, Argument.NotNull(name, typeof(NamePattern)).Trim(), 0);

    /// <summary>Gives the pattern as it was written, trimmed.</summary>
    /// <returns>The pattern's text.</returns>
    public override string ToString() => text;

    /// <summary>Matches the rest of a pattern against the rest of a name.</summary>
    private static bool Matches(string pattern, int p, string name, int n)
    {
        while (p < pattern.Length)
        {
            var symbol = pattern[p];
            if (symbol == '*')
            {
                for (var skip = n; skip <= name.Length; skip++)
                {
                    if (Matches(pattern, p + 1, name, skip))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (n >= name.Length || (symbol != '?' && char.ToUpperInvariant(symbol) != char.ToUpperInvariant(name[n])))
            {
                return false;
            }

            p++;
            n++;
        }

        return n == name.Length;
    }
}
