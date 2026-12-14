using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Rules;

using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Requests;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// A formatter that refuses to hand on a line longer than the longest greeting line a layout can
/// legitimately build (a Decorator and a validator layer). The sinks beneath have no limit of their
/// own, so a layout that repeated or ran away with its text would otherwise reach the terminal
/// whole; here it fails at the formatter, naming the formatter responsible and by how much it
/// overran.
/// </summary>
/// <typeparam name="T">The type of value formatted.</typeparam>
internal sealed class BoundedTextFormatter<T> : TextFormatterDecorator<T>
{
    /// <summary>The most visible characters a formatted line may have.</summary>
    public const int LongestLine = GreetingText.LongestLine;

    /// <summary>Creates the decorator; use <see cref="Over"/>.</summary>
    /// <param name="inner">The formatter whose text is measured.</param>
    /// <summary>Counts the requests and the rejected results, to say which request was rejected.</summary>
    private readonly RequestLedger _ledger = new();

    private BoundedTextFormatter(ITextFormatter<T> inner) : base(inner)
    {
    }

    /// <summary>Wraps a formatter.</summary>
    /// <param name="formatter">The formatter whose text is measured.</param>
    /// <returns>A formatter that fails instead of returning a line longer than <see cref="LongestLine"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static BoundedTextFormatter<T> Over(ITextFormatter<T> formatter) => new(formatter);

    /// <summary>Passes the text through when it is short enough.</summary>
    /// <param name="text">What the wrapped formatter returned.</param>
    /// <returns><paramref name="text"/>, unchanged.</returns>
    /// <exception cref="InvalidOperationException">The text is longer than <see cref="LongestLine"/> visible characters, or there is none.</exception>
    protected override string Review(string? text)
    {
        var request = _ledger.Begin();
        if (text is null)
        {
            throw Breach.Of($"The formatter {Decorations.Describe(Inner)} returned no text. {Decorations.Blame(Inner, "returned nothing", "dropped the text")}{_ledger.Failed(request)}").ToException();
        }

        // Most lines are far shorter than the limit, so the measuring (and the message) is only paid for when the cheap length check cannot clear the line.
        if (text.Length <= LongestLine)
        {
            return text;
        }

        var length = TextRules.Measure(text);
        if (length > LongestLine)
        {
            throw Breach.Of(TooLong(text, length) + _ledger.Failed(request)).ToException();
        }

        return text;
    }

    /// <summary>Says how a formatter overran the line limit.</summary>
    /// <param name="text">The line that is too long.</param>
    /// <param name="length">Its length in visible characters.</param>
    /// <returns>A sentence naming the wrapped formatter, the length, the limit, and where the line starts and goes over it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    private string TooLong(string text, int length) =>
        $"The {TypeNames.Of(Inner)} formatter produced a line of {length} characters, {length - LongestLine} more than the {LongestLine} a line may have. {TextRules.Overflow(text, LongestLine)}";
}
