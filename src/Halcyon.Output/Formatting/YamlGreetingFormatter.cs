using System.Text.Json;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting as one YAML sequence item holding a flow mapping,
/// <c>- {salutation: "Hello", recipient: "Ada", text: "Hello, Ada!"}</c>, so a run of greetings is a
/// YAML list another program can read. Every value is a double-quoted scalar (written the way JSON
/// writes a string, which YAML accepts), so punctuation, quotes and non-ASCII text are always safe.
/// </summary>
internal sealed class YamlGreetingFormatter : IGreetingFormatter
{
    /// <summary>The one formatter; it has no state.</summary>
    public static YamlGreetingFormatter Instance { get; } = new();

    /// <summary>Creates the formatter; use <see cref="Instance"/>.</summary>
    private YamlGreetingFormatter()
    {
    }

    /// <summary>Writes the greeting as a YAML list item on one line.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>The list item, with the greeting's salutation, its recipient and the sentence the classic layout makes of them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The YAML formatter has no greeting to write.");
        }

        return $"- {{salutation: {Quoted(value.Salutation.ToString())}, recipient: {Quoted(value.Recipient.ToString())}, text: {Quoted(GreetingLayout.Classic.Format(value))}}}";
    }

    /// <summary>Writes text as a double-quoted YAML scalar.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text in quotes with quotes, backslashes and non-ASCII characters escaped.</returns>
    private static string Quoted(string text) => JsonSerializer.Serialize(text);
}
