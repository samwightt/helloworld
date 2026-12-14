using Halcyon.Domain.Text.Lines;
using Halcyon.Output.Formatting;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Requests;
namespace Halcyon.Output.Formatting.Decorators;

/// <summary>
/// Decorates an <see cref="ITextFormatter{T}"/> so a formatter that breaks its contract by
/// returning no text fails at the formatter, with a clear message, instead of surfacing later as
/// a null passed to a sink.
/// </summary>
/// <typeparam name="T">The type of value rendered.</typeparam>
internal sealed class CheckedTextFormatter<T> : TextFormatterDecorator<T>
{
    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The formatter to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the formatting requests and the rejected results, to say which request was rejected.</summary>
    private readonly RequestLedger _ledger = new();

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
        var request = _ledger.Begin();
        if (text is null)
        {
            throw NoText(request).ToException();
        }

        var problems = LineText.ProblemsWith(text);
        if (problems.Count > 0)
        {
            throw Breach.Of(Unprintable(text, problems) + _ledger.Failed(request)).ToException();
        }

        return text;
    }

    /// <summary>Words the failure of a formatter that renders nothing, naming the formatter chain and where to look.</summary>
    /// <returns>The breach naming the wrapped formatter's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which request this was, counting from 1.</param>
    private Breach NoText(long request) =>
        Breach.Of($"The formatter {Decorations.Describe(Inner)} returned no text. {Decorations.Blame(Inner, "returned nothing", "dropped the text")}{_ledger.Failed(request)}");

    /// <summary>Says why a formatter's text is not one printable line.</summary>
    /// <param name="text">The offending text.</param>
    /// <param name="problems">What is wrong with it, from <see cref="LineText.ProblemsWith"/>.</param>
    /// <returns>A sentence naming the wrapped formatter, the problems, and how the text starts, so the culprit can be recognised.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    private string Unprintable(string text, IReadOnlyList<string> problems) =>
        $"The {TypeNames.Of(Inner)} formatter produced text containing {LineText.Say(problems)}; a line must be one printable line. The text starts \"{LineText.Safely(text, 40)}\".";
}
