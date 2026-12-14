using System.Security;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting as one line of XML, <c>&lt;greeting salutation="Hello" recipient="Ada"&gt;Hello, Ada!&lt;/greeting&gt;</c>,
/// so an XML tool can read what was said. The characters XML reserves (<c>&lt; &gt; &amp; " '</c>) are escaped.
/// </summary>
internal sealed class XmlGreetingFormatter : IGreetingFormatter
{
    /// <summary>The one formatter; it has no state.</summary>
    public static XmlGreetingFormatter Instance { get; } = new();

    /// <summary>Creates the formatter; use <see cref="Instance"/>.</summary>
    private XmlGreetingFormatter()
    {
    }

    /// <summary>Writes the greeting as an XML element on one line.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>A <c>greeting</c> element with the salutation and recipient as attributes and the sentence as its text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The XML formatter has no greeting to write.");
        }

        return $"<greeting salutation=\"{SecurityElement.Escape(value.Salutation.ToString())}\" recipient=\"{SecurityElement.Escape(value.Recipient.ToString())}\">{SecurityElement.Escape(GreetingLayout.Classic.Format(value))}</greeting>";
    }
}
