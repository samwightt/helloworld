using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Decoration;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Domain.Rendering.Renderers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so a renderer that breaks its contract by returning
/// no text fails loudly at the renderer, with a clear message, instead of as a null reference
/// somewhere downstream.
/// </summary>
internal sealed class CheckedGreetingRenderer : GreetingRendererDecorator
{
    /// <summary>Creates a checking decorator.</summary>
    /// <param name="inner">The renderer to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <summary>Counts the render requests and the empty answers, to say which request failed.</summary>
    private readonly RequestLedger _ledger = new();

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
    protected override GreetingText Review(GreetingText? text)
    {
        var request = _ledger.Begin();
        return text ?? throw NoText(request).ToException();
    }

    /// <summary>Words the failure of a renderer that renders nothing, naming the chain and where to look.</summary>
    /// <returns>The breach naming the wrapped object's whole chain, followed by who to suspect (<see cref="Decorations.Blame"/>).</returns>
    /// <param name="request">Which render request this was, counting from 1.</param>
    private Breach NoText(long request) =>
        Breach.Of($"The greeting renderer {Decorations.Describe(Inner)} returned no text. {Decorations.Blame(Inner, "returned nothing", "dropped the text")}{_ledger.Failed(request)}");
}
