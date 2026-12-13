using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>
/// Shares framed line templates (the Flyweight pattern, as <c>ExitCodePool</c> does for exit codes).
/// A <see cref="LineTemplate"/> is immutable and depends only on its separator and terminator, both
/// value objects, so every framing with the same punctuation can use one template instead of
/// building a new one for each line it frames. Templates are made on first request and kept; the
/// pool is read and written under an <see cref="ExclusiveGate"/>, so racing callers get the same
/// instance.
/// </summary>
internal sealed class LineTemplatePool
{
    /// <summary>The pool the rendering code shares.</summary>
    public static LineTemplatePool Shared { get; } = new();

    /// <summary>The templates made so far, by the punctuation that frames them.</summary>
    private readonly Dictionary<(Separator Separator, Terminator Terminator), LineTemplate> _templates = [];

    /// <summary>Makes a lookup and, on a miss, the creation that follows it one step.</summary>
    private readonly ExclusiveGate _gate = new();

    /// <summary>Creates an empty pool; use <see cref="Shared"/> outside tests.</summary>
    private LineTemplatePool()
    {
    }

    /// <summary>Gives the template that frames two parts with the given punctuation.</summary>
    /// <param name="separator">What goes between the parts.</param>
    /// <param name="terminator">What ends the line.</param>
    /// <returns>The one template for this punctuation; equal punctuation always gets the same instance.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public LineTemplate Framed(Separator separator, Terminator terminator) =>
        _gate.Compute((Argument.NotNull(separator), Argument.NotNull(terminator)), FramedOnce);

    /// <summary>Finds the template for a punctuation, or makes and keeps it.</summary>
    /// <param name="punctuation">The separator and terminator that frame the line.</param>
    /// <returns>The template for <paramref name="punctuation"/>.</returns>
    private LineTemplate FramedOnce((Separator Separator, Terminator Terminator) punctuation)
    {
        if (_templates.TryGetValue(punctuation, out var known))
        {
            return known;
        }

        var made = LineTemplate.Framed(punctuation.Separator, punctuation.Terminator);
        _templates[punctuation] = made;
        return made;
    }
}
