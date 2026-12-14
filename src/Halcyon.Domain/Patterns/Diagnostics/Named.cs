using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// A thing that carries a short name of its own and explains itself with it. The standard layers of
/// every stack are private nested classes, whose type names (<c>CheckedLayer</c>) say little in the
/// "Stack: A &gt; B &gt; C" line of a failure message; deriving from this class gives a layer a
/// plain name for that line instead, without each stack declaring its own copy of the same few members.
/// </summary>
internal abstract class Named : IExplained
{
    /// <summary>The longest name allowed, in visible characters; a name is a label in a "Stack: A &gt; B" line, not a sentence.</summary>
    public const int LongestName = 64;

    /// <summary>What the thing calls itself.</summary>
    private readonly string _name;

    /// <summary>Creates the thing.</summary>
    /// <param name="name">What it calls itself in a message.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, blank or has a line break, which would split the "Stack:" line of a message.</exception>
    protected Named(string name)
    {
        Presence.NotBlank(name, "A name");
        _name = LineText.Require(name.Trim(), LongestName);
    }

    /// <inheritdoc />
    public string Explain() => _name;
}
