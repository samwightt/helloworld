using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Rendering.Renderers.Stacking;
using Halcyon.Domain.Patterns.Lazy;

namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Shares one fully stacked renderer per punctuation (the Flyweight pattern, as the line template
/// pool does for templates). Rendering a greeting used to build a new renderer stack for every
/// call, so the memo inside each stack started empty and could never save any work. Taking the
/// renderer from here means every greeting rendered with the same punctuation goes through the same
/// stack, so its memo remembers what it has rendered and equal greetings are rendered once.
/// </summary>
internal sealed class RendererPool
{
    /// <summary>How many punctuations the pool keeps a renderer for; far more than any application uses.</summary>
    private const int Capacity = 16;

    /// <summary>The pool the rendering code shares.</summary>
    public static RendererPool Shared { get; } = new();

    /// <summary>The renderers made so far, by the punctuation they render with.</summary>
    private readonly BoundedMemo<Punctuation, IGreetingRenderer> _renderers = BoundedMemo<Punctuation, IGreetingRenderer>.Holding(Capacity);

    /// <summary>Creates an empty pool; use <see cref="Shared"/> outside tests.</summary>
    private RendererPool()
    {
    }

    /// <summary>Gives the renderer for a punctuation.</summary>
    /// <param name="punctuation">How lines are punctuated.</param>
    /// <returns>The one stacked renderer for <paramref name="punctuation"/>; equal punctuation gets the same instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    public IGreetingRenderer For(Punctuation punctuation) =>
        _renderers.GetOrCreate(Argument.NotNull(punctuation), static known => RendererStack.Safe(GreetingRenderer.Using(known)));
}
