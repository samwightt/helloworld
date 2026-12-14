using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Domain.Rendering.Renderers.Decorators;

/// <summary>
/// Decorates an <see cref="IGreetingRenderer"/> so a missing greeting is refused before the
/// renderer sees it, with the same <see cref="ArgumentNullException"/> whichever renderer is behind
/// it. The guard every other stack in the solution has at its door (formatters, writers), so no
/// renderer implementation has to check its own input.
/// </summary>
internal sealed class GuardedGreetingRenderer : Decorator<IGreetingRenderer>, IGreetingRenderer
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The renderer to guard.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    private GuardedGreetingRenderer(IGreetingRenderer inner) : base(inner)
    {
    }

    /// <summary>Wraps a renderer so greetings are checked before it sees them.</summary>
    /// <param name="renderer">The renderer to guard.</param>
    /// <returns>A renderer that refuses a missing greeting and otherwise renders with <paramref name="renderer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="renderer"/> is <see langword="null"/>.</exception>
    public static GuardedGreetingRenderer Over(IGreetingRenderer renderer) => new(renderer);

    /// <summary>How many greetings this renderer has been asked to render, whether or not it coped.</summary>
    private int _asked;

    /// <summary>How many of those it failed on.</summary>
    private int _failed;

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The renderer refused the greeting; the message says which greeting, which request this was and how many earlier ones failed, and the renderer's own failure is the cause.</exception>
    public GreetingText Render(Greeting greeting)
    {
        if (greeting is null)
        {
            throw Absence.Asked(TypeNames.Of(Inner), "to render", "greeting", nameof(greeting));
        }

        var request = Interlocked.Increment(ref _asked);
        try
        {
            return Inner.Render(greeting);
        }
        catch (ArgumentException failure) when (failure is not ArgumentNullException)
        {
            throw Refused(greeting, request, Interlocked.Increment(ref _failed) - 1, failure);
        }
    }

    /// <summary>Makes the failure of a renderer that refused a greeting.</summary>
    /// <param name="greeting">The greeting that was refused.</param>
    /// <param name="request">Which request to this renderer it was, counted from 1.</param>
    /// <param name="earlierFailures">How many earlier requests also failed.</param>
    /// <param name="cause">What the renderer threw.</param>
    /// <returns>An <see cref="ArgumentException"/> of the same kind, with the same parameter name, whose message names the greeting and the request.</returns>
    private ArgumentException Refused(Greeting greeting, int request, int earlierFailures, ArgumentException cause)
    {
        return new ArgumentException(
            $"The renderer {Decorations.Describe(Inner)} could not render the greeting {greeting.Describe()} (request {request}{Earlier(earlierFailures)}): {Halcyon.Domain.Patterns.Diagnostics.ArgumentFailures.Reason(cause)}",
            cause.ParamName,
            cause);
    }

    /// <summary>Words how many earlier requests failed, when any did.</summary>
    /// <param name="earlierFailures">The number of earlier failures.</param>
    /// <returns>An empty string for none, otherwise ", after N earlier failure(s)".</returns>
    private static string Earlier(int earlierFailures)
    {
        if (earlierFailures <= 0)
        {
            return string.Empty;
        }

        return earlierFailures == 1 ? ", after 1 earlier failure" : $", after {earlierFailures} earlier failures";
    }
}
