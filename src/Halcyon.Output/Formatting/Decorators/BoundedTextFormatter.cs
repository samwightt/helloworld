using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;
using Halcyon.Domain.Text.Rules;

using Halcyon.Domain.Patterns.Decoration;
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
        var present = Breach.Of("The formatter returned no text.").About(Inner).Unless(text);
        var length = TextRules.Measure(present);
        Breach.Of($"The {TypeNames.Of(Inner)} formatter produced a line of {length} characters, {length - LongestLine} more than the {LongestLine} a line may have.")
            .UnlessHolds(length <= LongestLine);
        return present;
    }
}
