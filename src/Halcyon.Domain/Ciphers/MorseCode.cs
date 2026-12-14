namespace Halcyon.Domain.Ciphers;

/// <summary>
/// International Morse code: letters and digits as dots and dashes, letters separated by a space and words by <c> / </c>.
/// Encoding upper-cases the text; characters Morse has no code for are refused.
/// </summary>
internal sealed class MorseCode : ITextCipher
{
    private static readonly Dictionary<char, string> Codes = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".", ['F'] = "..-.", ['G'] = "--.", ['H'] = "....",
        ['I'] = "..", ['J'] = ".---", ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--", ['N'] = "-.", ['O'] = "---", ['P'] = ".--.",
        ['Q'] = "--.-", ['R'] = ".-.", ['S'] = "...", ['T'] = "-", ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-",
        ['Y'] = "-.--", ['Z'] = "--..", ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-",
        ['5'] = ".....", ['6'] = "-....", ['7'] = "--...", ['8'] = "---..", ['9'] = "----.",
    };

    private static readonly Dictionary<string, char> Letters = Codes.ToDictionary(pair => pair.Value, pair => pair.Key);

    /// <inheritdoc />
    public string Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var words = text.ToUpperInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" / ", words.Select(word => string.Join(' ', word.Select(c =>
            Codes.TryGetValue(c, out var code) ? code : throw new ArgumentException($"Morse code has no symbol for '{c}'; use letters and digits.", nameof(text))))));
    }

    /// <inheritdoc />
    public string Decode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var words = text.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words.Select(word => string.Concat(word.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(symbol =>
            Letters.TryGetValue(symbol, out var letter) ? letter.ToString() : throw new ArgumentException($"'{symbol}' is not a Morse letter; write dots and dashes, a space between letters and ' / ' between words.", nameof(text))))));
    }
}
