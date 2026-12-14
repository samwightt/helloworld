using Halcyon.Domain.Text.Lines;
using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Decorates an <see cref="ITextFormatter{T}"/> so a formatter that breaks its contract by
/// returning no text fails at the formatter, with a clear message, instead of surfacing later as
/// a null passed to a sink.
/// </summary>
/// <typeparam name="T">The type of value rendered.</typeparam>
internal sealed class CheckedTextFormatter<T> : TextFormatterDecorator<T>
{
    /// <summary>The breach of a formatter that renders nothing.</summary>
    private static readonly Breach NoText = Breach.Of("The formatter returned no text.");

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The formatter to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedTextFormatter(ITextFormatter<T> inner) : base(inner)
    {
    }

    /// <summary>Wraps a formatter so its output is checked.</summary>
    /// <param name="formatter">The formatter to check.</param>
    /// <returns>A formatter that renders as <paramref name="formatter"/> does, or fails if it renders no text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="formatter"/> is <see langword="null"/>.</exception>
    public static CheckedTextFormatter<T> Over(ITextFormatter<T> formatter) => new(formatter);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped formatter returned no text.</exception>
    protected override string Review(string? text)
    {
        var present = NoText.About(Inner).Unless(text);
        var problems = LineText.ProblemsWith(present);
        Breach.Of($"The {TypeNames.Of(Inner)} formatter produced text containing {LineText.Say(problems)}; a line must be one printable line.")
            .UnlessHolds(problems.Count == 0);
        return present;
    }
}
