using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Lazy;

namespace Halcyon.Domain.Rendering.Templates;

/// <summary>
/// Shares framed line templates (the Flyweight pattern, as <c>ExitCodePool</c> does for exit codes).
/// A <see cref="LineTemplate"/> is immutable and depends only on its separator and terminator, both
/// value objects, so every framing with the same punctuation can use one template instead of
/// building a new one for each line it frames. Templates are made on first request and kept; the
/// pool is read and written under an <see cref="BoundedMemo{TKey, TValue}"/>, so racing callers get the same
/// instance.
/// </summary>
internal sealed class LineTemplatePool
{
    /// <summary>How many punctuations the pool keeps templates for; far more than any application uses.</summary>
    private const int Capacity = 64;

    /// <summary>The pool the rendering code shares.</summary>
    public static LineTemplatePool Shared { get; } = new();

    /// <summary>The templates made so far, by the punctuation that frames them.</summary>
    private readonly BoundedMemo<(Separator Separator, Terminator Terminator), LineTemplate> _templates = BoundedMemo<(Separator Separator, Terminator Terminator), LineTemplate>.Holding(Capacity);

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
        _templates.GetOrCreate((Argument.NotNull(separator), Argument.NotNull(terminator)), static punctuation => LineTemplate.Framed(punctuation.Separator, punctuation.Terminator));
}
