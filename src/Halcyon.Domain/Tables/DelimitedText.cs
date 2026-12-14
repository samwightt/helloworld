using System.Text;

namespace Halcyon.Domain.Tables;

/// <summary>Reads delimiter-separated text (CSV, TSV) into rows of fields, following RFC 4180: fields may be quoted, a doubled quote inside a quoted field is one quote, and a quoted field may contain the delimiter and line breaks.</summary>
internal static class DelimitedText
{
    /// <summary>Splits text into rows.</summary>
    /// <param name="text">The text; both <c>\n</c> and <c>\r\n</c> end rows, and a final line break does not start another row.</param>
    /// <param name="delimiter">The character between fields (not a quote or line break).</param>
    /// <returns>The rows, each a list of fields. Blank lines are skipped. Rows may have different lengths.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="delimiter"/> is a quote or a line break.</exception>
    /// <exception cref="FormatException">A quoted field is never closed, or text follows a closing quote before the next delimiter.</exception>
    public static IReadOnlyList<IReadOnlyList<string>> Parse(string text, char delimiter)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (delimiter is '"' or '\n' or '\r')
        {
            throw new ArgumentException("The delimiter cannot be a quote or a line break.", nameof(delimiter));
        }

        var rows = new List<IReadOnlyList<string>>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var line = 1;
        var rowHasContent = false;
        var index = 0;
        while (index < text.Length)
        {
            var c = text[index];
            if (c == '"' && field.Length == 0)
            {
                index = ReadQuoted(text, index + 1, field, delimiter, line, out var newLines);
                line += newLines;
                rowHasContent = true;
                continue;
            }

            if (c == delimiter)
            {
                fields.Add(field.ToString());
                field.Clear();
                rowHasContent = true;
            }
            else if (c is '\n' or '\r')
            {
                if (c == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
                {
                    index++;
                }

                EndRow(rows, fields, field, ref rowHasContent);
                line++;
            }
            else
            {
                field.Append(c);
                rowHasContent = true;
            }

            index++;
        }

        EndRow(rows, fields, field, ref rowHasContent);
        return rows;
    }

    private static void EndRow(List<IReadOnlyList<string>> rows, List<string> fields, StringBuilder field, ref bool rowHasContent)
    {
        if (rowHasContent)
        {
            fields.Add(field.ToString());
            rows.Add(fields.ToArray());
        }

        fields.Clear();
        field.Clear();
        rowHasContent = false;
    }

    private static int ReadQuoted(string text, int index, StringBuilder field, char delimiter, int line, out int newLines)
    {
        newLines = 0;
        while (index < text.Length)
        {
            var c = text[index];
            if (c == '"')
            {
                if (index + 1 < text.Length && text[index + 1] == '"')
                {
                    field.Append('"');
                    index += 2;
                    continue;
                }

                var after = index + 1;
                if (after < text.Length && text[after] != delimiter && text[after] is not ('\n' or '\r'))
                {
                    throw new FormatException($"Unexpected '{text[after]}' after a closing quote on line {line + newLines}.");
                }

                return after;
            }

            if (c == '\n')
            {
                newLines++;
            }

            field.Append(c);
            index++;
        }

        throw new FormatException($"The quoted field on line {line} is never closed.");
    }
}
