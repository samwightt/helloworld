using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options whose value is text that ends up in the output (prefix, suffix, header, separator and so on), checking that it can be printed.</summary>
internal static class PrintableTextOptions
{
    /// <summary>Checks that each named option, when given, holds text that can be printed.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="options">The names of the text options to check, in the order they are reported.</param>
    /// <param name="problem">A sentence saying which option's text cannot be used and why, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every given option holds printable text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, IEnumerable<string> options, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(options);

        foreach (var option in options)
        {
            if (values.TryGetValue(option, out var text) && !TryUse(text, out var reason))
            {
                problem = $"{option} cannot be used: {reason}";
                return false;
            }
        }

        problem = null;
        return true;
    }

    /// <summary>Checks that a piece of text is acceptable in a line, by building a layout with it.</summary>
    /// <param name="text">The text.</param>
    /// <param name="reason">Why the text was refused, when it was.</param>
    /// <returns><see langword="true"/> when the text can be used as a separator and as a terminator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryUse(string text, out string reason)
    {
        ArgumentNullException.ThrowIfNull(text);
        try
        {
            _ = new GreetingLayout(text, text);
            reason = "";
            return true;
        }
        catch (ArgumentException failure)
        {
            reason = failure.Message.Split('\n')[0].TrimEnd('.');
            return false;
        }
    }
}
