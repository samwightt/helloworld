using System.Text.Json;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting as one line of JSON, <c>{"salutation":"Hello","recipient":"Ada","text":"Hello, Ada!"}</c>,
/// so another program can read what was said without parsing the sentence. Non-ASCII characters are escaped
/// (<c>\u4F60</c>), so the line is plain ASCII and never contains the control characters the printing rules refuse.
/// </summary>
internal sealed class JsonGreetingFormatter : IGreetingFormatter
{
    /// <summary>The one formatter; it has no state.</summary>
    public static JsonGreetingFormatter Instance { get; } = new();

    /// <summary>Creates the formatter; use <see cref="Instance"/>.</summary>
    private JsonGreetingFormatter()
    {
    }

    /// <summary>Writes the greeting as a JSON object on one line.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>The object, with the greeting's salutation, its recipient and the sentence the classic layout makes of them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The JSON formatter has no greeting to write.");
        }

        return JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["salutation"] = value.Salutation.ToString(),
            ["recipient"] = value.Recipient.ToString(),
            ["text"] = GreetingLayout.Classic.Format(value),
        });
    }
}
