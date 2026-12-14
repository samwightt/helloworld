using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting as one line of CSV, <c>Hello,Ada,"Hello, Ada!"</c>: salutation, recipient and the
/// sentence the classic layout makes of them, so a spreadsheet can read what was said. A field that holds
/// a comma or a quote is wrapped in quotes with inner quotes doubled, as RFC 4180 says.
/// </summary>
internal sealed class CsvGreetingFormatter : IGreetingFormatter
{
    /// <summary>The one formatter; it has no state.</summary>
    public static CsvGreetingFormatter Instance { get; } = new();

    /// <summary>Creates the formatter; use <see cref="Instance"/>.</summary>
    private CsvGreetingFormatter()
    {
    }

    /// <summary>Writes the greeting as a CSV record on one line.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>The salutation, recipient and sentence, comma separated and quoted where needed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The CSV formatter has no greeting to write.");
        }

        return string.Join(",", new[] { value.Salutation.ToString(), value.Recipient.ToString(), GreetingLayout.Classic.Format(value) }.Select(Field));
    }

    /// <summary>Quotes a field when it needs it.</summary>
    /// <param name="text">The field's text.</param>
    /// <returns>The text, in quotes with inner quotes doubled when it holds a comma or a quote; otherwise as it is.</returns>
    private static string Field(string text) =>
        text.AsSpan().IndexOfAny(',', '"') >= 0 ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
}
