using System.Text;

namespace Halcyon.Domain.Text.RunLength;

/// <summary>
/// Run-length encoding of text: a run of two or more equal characters becomes its length followed by the character
/// (<c>aaab</c> is <c>3ab</c>). Digits, backslashes and line breaks are written as <c>\1</c>, <c>\\</c>, <c>\n</c> and <c>\r</c>
/// so the encoded form is always unambiguous and single-line.
/// </summary>
internal static class RunLengthCodec
{
    /// <summary>The most characters a decoded text may have, so a hostile count cannot exhaust memory.</summary>
    public const int MaxDecodedLength = 10_000_000;

    /// <summary>Encodes <paramref name="text" />.</summary>
    /// <param name="text">The text to compress.</param>
    /// <returns>The run-length form; shorter than the text when it has long runs, longer when it has many digits or short runs of escaped characters.</returns>
    public static string Encode(string text)
    {
        var result = new StringBuilder();
        var index = 0;
        while (index < text.Length)
        {
            var run = 1;
            while (index + run < text.Length && text[index + run] == text[index])
            {
                run++;
            }

            if (run > 1)
            {
                result.Append(run);
            }

            result.Append(Escape(text[index]));
            index += run;
        }

        return result.ToString();
    }

    /// <summary>Decodes text produced by <see cref="Encode" />.</summary>
    /// <param name="encoded">The run-length form.</param>
    /// <returns>The original text.</returns>
    /// <exception cref="FormatException">The input ends in the middle of a run or escape, has a zero count or an unknown escape, or would decode to more than <see cref="MaxDecodedLength" /> characters.</exception>
    public static string Decode(string encoded)
    {
        var result = new StringBuilder();
        var index = 0;
        while (index < encoded.Length)
        {
            var count = 1;
            if (char.IsAsciiDigit(encoded[index]))
            {
                var start = index;
                while (index < encoded.Length && char.IsAsciiDigit(encoded[index]))
                {
                    index++;
                }

                if (!int.TryParse(encoded.AsSpan(start, index - start), out count) || count < 1)
                {
                    throw new FormatException($"Bad run length '{encoded[start..index]}'.");
                }

                if (index == encoded.Length)
                {
                    throw new FormatException($"The run length {count} has no character after it.");
                }
            }

            var character = encoded[index++];
            if (character == '\\')
            {
                character = Unescape(encoded, ref index);
            }

            if (result.Length + (long)count > MaxDecodedLength)
            {
                throw new FormatException($"The text would decode to more than {MaxDecodedLength} characters.");
            }

            result.Append(character, count);
        }

        return result.ToString();
    }

    private static string Escape(char character) => character switch
    {
        '\\' => "\\\\",
        '\n' => "\\n",
        '\r' => "\\r",
        >= '0' and <= '9' => "\\" + character,
        _ => character.ToString(),
    };

    private static char Unescape(string encoded, ref int index)
    {
        if (index == encoded.Length)
        {
            throw new FormatException("The input ends after a backslash.");
        }

        var escaped = encoded[index++];
        return escaped switch
        {
            'n' => '\n',
            'r' => '\r',
            '\\' or (>= '0' and <= '9') => escaped,
            _ => throw new FormatException($"Unknown escape '\\{escaped}'."),
        };
    }
}
