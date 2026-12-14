using System.Net;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting as one HTML list item, <c>&lt;li&gt;Hello, Ada!&lt;/li&gt;</c>, so a run can be pasted between
/// <c>&lt;ul&gt;</c> tags. The characters HTML reserves (<c>&lt; &gt; &amp; " '</c>) are escaped.
/// </summary>
internal sealed class HtmlGreetingFormatter : IGreetingFormatter
{
    /// <summary>The one formatter; it has no state.</summary>
    public static HtmlGreetingFormatter Instance { get; } = new();

    /// <summary>Creates the formatter; use <see cref="Instance"/>.</summary>
    private HtmlGreetingFormatter()
    {
    }

    /// <summary>Writes the greeting as an HTML list item on one line.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>An <c>li</c> element holding the escaped sentence.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The HTML formatter has no greeting to write.");
        }

        return $"<li>{WebUtility.HtmlEncode(GreetingLayout.Classic.Format(value))}</li>";
    }
}
