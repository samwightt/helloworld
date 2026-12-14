using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so a renderer that breaks its contract by returning
/// no text fails loudly at the renderer, with a clear message, instead of as a null reference
/// somewhere downstream.
/// </summary>
internal sealed class CheckedGreetingRenderer : GreetingRendererDecorator
{
    /// <summary>The breach of a renderer that supplies nothing.</summary>
    private static readonly Breach NoText = Breach.Of("The greeting renderer returned no text.");

    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The renderer to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private CheckedGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Wraps a renderer so its results are checked.</summary>
    /// <param name="renderer">The renderer to check.</param>
    /// <returns>A renderer that supplies <paramref name="renderer"/>'s text, or fails if it supplies none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static CheckedGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The wrapped renderer returned no text.</exception>
    protected override GreetingText Review(GreetingText? text) => NoText.About(Inner).Unless(text);
}
