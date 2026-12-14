using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Halcyon.Domain.Json;

/// <summary>
/// Reads JSON text, picks a value out of it with a path such as <c>users[0].name</c>, and writes values back as text.
/// </summary>
internal static class JsonQuery
{
    private static readonly JsonSerializerOptions Pretty = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly JsonSerializerOptions Compact = new() { WriteIndented = false, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>
    /// Parses JSON text.
    /// </summary>
    /// <param name="json">The text.</param>
    /// <returns>The root value; <see langword="null" /> when the text is the JSON literal <c>null</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The text is not valid JSON; the message says where.</exception>
    public static JsonNode? Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        try
        {
            return JsonNode.Parse(json, documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        }
        catch (JsonException failure)
        {
            throw new FormatException($"Not valid JSON: {failure.Message}");
        }
    }

    /// <summary>
    /// Follows a path from a value. A path is property names separated by dots and array positions in brackets: <c>a.b[0].c</c>, <c>[2]</c>, <c>name</c>;
    /// the empty path is the value itself. A property name with unusual characters can be written <c>["it's"]</c>.
    /// </summary>
    /// <param name="root">Where to start.</param>
    /// <param name="path">The path.</param>
    /// <returns>The value found; <see langword="null" /> for a JSON <c>null</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="path" /> is malformed.</exception>
    /// <exception cref="KeyNotFoundException">Some step of the path does not exist; the message says which.</exception>
    public static JsonNode? Select(JsonNode? root, string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        var current = root;
        var walked = "";
        foreach (var step in Steps(path).ToList())
        {
            var shown = step.Index is { } position ? $"[{position}]" : (walked.Length == 0 ? step.Name : "." + step.Name);
            var next = step.Index is { } index
                ? (current is JsonArray array && index < array.Count ? (true, array[index]) : (false, null))
                : (current is JsonObject obj && obj.TryGetPropertyValue(step.Name!, out var found) ? (true, found) : (false, null));
            if (!next.Item1)
            {
                throw new KeyNotFoundException($"There is nothing at '{walked}{shown}'.");
            }

            current = next.Item2;
            walked += shown;
        }

        return current;
    }

    /// <summary>
    /// Lists what a value contains.
    /// </summary>
    /// <param name="node">The value.</param>
    /// <returns>An object's property names, or an array's positions (<c>0</c>, <c>1</c>, ...); empty for anything else.</returns>
    public static IReadOnlyList<string> Keys(JsonNode? node) => node switch
    {
        JsonObject obj => obj.Select(pair => pair.Key).ToList(),
        JsonArray array => Enumerable.Range(0, array.Count).Select(i => i.ToString(CultureInfo.InvariantCulture)).ToList(),
        _ => [],
    };

    /// <summary>
    /// Writes a value as text.
    /// </summary>
    /// <param name="node">The value.</param>
    /// <param name="pretty">Whether to indent it over several lines, rather than writing it on one.</param>
    /// <param name="raw">Whether a string is written as its text without quotes.</param>
    /// <returns>The JSON text of the value (<c>null</c> for a JSON null).</returns>
    public static string Write(JsonNode? node, bool pretty, bool raw)
    {
        if (node is null)
        {
            return "null";
        }

        return raw && node is JsonValue value && value.TryGetValue<string>(out var text)
            ? text
            : node.ToJsonString(pretty ? Pretty : Compact);
    }

    private static IEnumerable<(string? Name, int? Index)> Steps(string path)
    {
        var position = 0;
        while (position < path.Length)
        {
            if (path[position] == '.')
            {
                position++;
                if (position >= path.Length || path[position] is '.' or '[')
                {
                    throw new ArgumentException($"Expected a name after the dot at position {position}.", nameof(path));
                }
            }
            else if (position > 0 && path[position] != '[')
            {
                throw new ArgumentException($"Expected '.' or '[' at position {position + 1}.", nameof(path));
            }

            if (path[position] == '[')
            {
                var close = path.IndexOf(']', position);
                if (close < 0)
                {
                    throw new ArgumentException($"The '[' at position {position + 1} is never closed.", nameof(path));
                }

                var inside = path[(position + 1)..close];
                if (inside.Length >= 2 && inside[0] == '"' && inside[^1] == '"')
                {
                    yield return (inside[1..^1], null);
                }
                else if (int.TryParse(inside, NumberStyles.None, CultureInfo.InvariantCulture, out var index))
                {
                    yield return (null, index);
                }
                else
                {
                    throw new ArgumentException($"Expected a whole number or a quoted name in brackets at position {position + 1}, not '[{inside}]'.", nameof(path));
                }

                position = close + 1;
            }
            else
            {
                var end = path.IndexOfAny(['.', '['], position);
                end = end < 0 ? path.Length : end;
                yield return (path[position..end], null);
                position = end;
            }
        }
    }
}
