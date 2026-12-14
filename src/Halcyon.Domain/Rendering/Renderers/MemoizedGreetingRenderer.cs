using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Domain.Rendering.Renderers;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> with a memo (the Flyweight idea applied to rendering):
/// rendering is a pure function of the greeting, so the text for a greeting is produced once and
/// the same <see cref="GreetingText"/> is handed back for every equal greeting afterwards. A
/// renderer used for many equal greetings therefore pays for the template once, and callers see
/// no difference except that the work is not repeated. The memo holds a bounded number of
/// greetings, forgetting the least recently used first. The memo is read and written under an
/// <see cref="ExclusiveGate"/>, so racing callers cannot render the same greeting twice.
/// </summary>
internal sealed class MemoizedGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>How many greetings the memo keeps unless told otherwise.</summary>
    public const int DefaultCapacity = 32;

    /// <summary>The text already rendered, by the greeting it was rendered for.</summary>
    private readonly Dictionary<Greeting, (GreetingText Text, LinkedListNode<Greeting> Place)> _rendered = [];

    /// <summary>The remembered greetings, least recently used first, so that is the one forgotten when the memo is full.</summary>
    private readonly LinkedList<Greeting> _order = new();

    /// <summary>The most greetings the memo keeps, so a long-lived renderer cannot grow without bound.</summary>
    private readonly int _capacity;

    /// <summary>Makes looking a greeting up and rendering it on a miss one step.</summary>
    private readonly ExclusiveGate _gate = new();

    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer whose results are remembered.</param>
    /// <param name="capacity">The most greetings to remember.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is not positive.</exception>
    private MemoizedGreetingRenderer(IGreetingRenderer inner, int capacity) : base(inner)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _capacity = capacity;
    }

    /// <summary>Wraps a renderer so it renders each distinct greeting once.</summary>
    /// <param name="renderer">The renderer to remember.</param>
    /// <returns>A renderer that gives back the first rendering of every equal greeting.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static MemoizedGreetingRenderer Over(IGreetingRenderer renderer) => Over(renderer, DefaultCapacity);

    /// <summary>Wraps a renderer so it renders each distinct greeting once, remembering at most a number of them.</summary>
    /// <param name="renderer">The renderer to remember.</param>
    /// <param name="capacity">The most greetings to remember; when full, the least recently used is forgotten (and rendered again if it comes back).</param>
    /// <returns>A renderer that gives back the first rendering of every equal greeting it still remembers.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is not positive.</exception>
    public static MemoizedGreetingRenderer Over(IGreetingRenderer renderer, int capacity) => new(renderer, capacity);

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
            Touch(known.Place);
            return known.Text;
        }

        var text = Inner.Render(greeting);
        Remember(greeting, text);
        return text;
    }

    /// <summary>Marks a remembered greeting as the most recently used.</summary>
    /// <param name="place">The greeting's place in the order of use.</param>
    private void Touch(LinkedListNode<Greeting> place)
    {
        _order.Remove(place);
        _order.AddLast(place);
    }

    /// <summary>Keeps a rendering, first forgetting the least recently used one if the memo is full.</summary>
    /// <param name="greeting">The greeting that was rendered.</param>
    /// <param name="text">Its rendering.</param>
    private void Remember(Greeting greeting, GreetingText text)
    {
        if (_order.Count == _capacity)
        {
            _rendered.Remove(_order.First!.Value);
            _order.RemoveFirst();
        }

        _rendered[greeting] = (text, _order.AddLast(greeting));
    }
}
