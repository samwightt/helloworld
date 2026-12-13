using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> with a memo (the Flyweight idea applied to rendering):
/// rendering is a pure function of the greeting, so the text for a greeting is produced once and
/// the same <see cref="GreetingText"/> is handed back for every equal greeting afterwards. A
/// renderer used for many equal greetings therefore pays for the template once, and callers see
/// no difference except that the work is not repeated. The memo is read and written under an
/// <see cref="ExclusiveGate"/>, so racing callers cannot render the same greeting twice.
/// </summary>
internal sealed class MemoizedGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>The text already rendered, by the greeting it was rendered for.</summary>
    private readonly Dictionary<Greeting, GreetingText> _rendered = [];

    /// <summary>Makes looking a greeting up and rendering it on a miss one step.</summary>
    private readonly ExclusiveGate _gate = new();

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer whose results are remembered.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private MemoizedGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Wraps a renderer so it renders each distinct greeting once.</summary>
    /// <param name="renderer">The renderer to remember.</param>
    /// <returns>A renderer that gives back the first rendering of every equal greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static MemoizedGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever the wrapped renderer throws propagates and nothing is remembered.</exception>
    public GreetingText Render(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return _gate.Compute(greeting, RenderOnce);
    }

    /// <summary>Finds the remembered text for a greeting, or renders and remembers it.</summary>
    /// <param name="greeting">The greeting to render.</param>
    /// <returns>The text for <paramref name="greeting"/>.</returns>
    private GreetingText RenderOnce(Greeting greeting)
    {
        if (_rendered.TryGetValue(greeting, out var known))
        {
            return known;
        }

        var text = Inner.Render(greeting);
        _rendered[greeting] = text;
        return text;
    }
}
