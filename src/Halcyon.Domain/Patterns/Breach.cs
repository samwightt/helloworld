using Halcyon.Domain.Text;
namespace Halcyon.Domain.Patterns;

/// <summary>
/// A named way a collaborator can break its contract (a value object): "the greeting source
/// returned no greeting", "the formatter returned no text". Replaces the bare message strings the
/// guards used to pass around, so each breach is declared once as a constant of the class that
/// guards against it, carries its own wording, and knows how to turn into the failure that
/// reports it. An interface promises results the type system cannot always enforce across
/// implementations; a breach is where a broken promise becomes a clear
/// <see cref="InvalidOperationException"/> at the point it happens.
/// </summary>
internal sealed record Breach
{
    /// <summary>Creates a breach with the given wording.</summary>
    /// <param name="message">What went wrong, naming what was promised.</param>
    /// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="message"/> is empty or only whitespace.</exception>
    private Breach(string message) => Message = NonBlankText.Normalize(message);

    /// <summary>Names a way a contract can be broken.</summary>
    /// <param name="message">What went wrong, naming what was promised.</param>
    /// <returns>The breach described by <paramref name="message"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="message"/> is empty or only whitespace.</exception>
    public static Breach Of(string message) => new(message);

    /// <summary>What went wrong, naming what was promised.</summary>
    public string Message { get; }

    /// <summary>
    /// The failure that reports this breach, for code that decides it must refuse and wants to
    /// <c>throw</c> it itself (so the compiler sees the path end) rather than call a check that
    /// throws on its behalf. The same exception <see cref="UnlessHolds"/> and <see cref="Unless{T}"/> throw.
    /// </summary>
    /// <returns>An <see cref="InvalidOperationException"/> whose message is this breach's.</returns>
    public InvalidOperationException ToException() => new(Message);

    /// <summary>
    /// Checks a promise that is a condition rather than a value (a receipt is for the greeting
    /// delivered, a writer is not already delivering): returns quietly when it holds, and fails
    /// with this breach when it does not. The condition counterpart of <see cref="Unless{T}"/>, so
    /// guards state their promise as a breach and a condition instead of an inline throw.
    /// </summary>
    /// <param name="holds">Whether the promise was kept.</param>
    /// <exception cref="InvalidOperationException"><paramref name="holds"/> is <see langword="false"/>; the message is this breach's.</exception>
    public void UnlessHolds(bool holds)
    {
        if (!holds)
        {
            throw new InvalidOperationException(Message);
        }
    }

    /// <summary>Returns a value a collaborator promised to supply, or fails with this breach if it supplied none.</summary>
    /// <typeparam name="T">The type of value promised.</typeparam>
    /// <param name="value">What the collaborator returned.</param>
    /// <returns><paramref name="value"/>, known not to be <see langword="null"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="value"/> is <see langword="null"/>; the message is this breach's.</exception>
    public T Unless<T>(T? value)
        where T : class =>
        value ?? throw new InvalidOperationException(Message);

    /// <summary>
    /// Returns a result of any type a collaborator promised to supply, or fails with this breach if
    /// it supplied none. The unconstrained counterpart of <see cref="Unless{T}"/>, for generic
    /// code that cannot say its results are reference types: a value type is always present, and
    /// only a null reference or an empty nullable is a breach.
    /// </summary>
    /// <typeparam name="T">The type of result promised.</typeparam>
    /// <param name="result">What the collaborator returned.</param>
    /// <returns><paramref name="result"/>, known to be present.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="result"/> is <see langword="null"/>; the message is this breach's.</exception>
    public T Unmet<T>(T result) =>
        result is null ? throw new InvalidOperationException(Message) : result;

    /// <inheritdoc />
    public override string ToString() => Message;
}
