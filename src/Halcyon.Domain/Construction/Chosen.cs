using Halcyon.Domain.Patterns;

namespace Halcyon.Domain.Construction;

/// <summary>
/// A choice that may not have been made yet (the Option pattern): either nothing, or a value.
/// Lets the builder say "nothing chosen so far" with a type instead of a null field it then has to
/// suppress warnings about, and makes reading a value that was never chosen a clear failure
/// instead of a null reference.
/// </summary>
/// <typeparam name="T">The type of the thing chosen.</typeparam>
internal sealed class Chosen<T>
    where T : class
{
    /// <summary>The value chosen, or <see langword="null"/> if none.</summary>
    private readonly T? _value;

    /// <summary>Creates a choice.</summary>
    /// <param name="value">The value chosen, or <see langword="null"/> for no choice.</param>
    private Chosen(T? value) => _value = value;

    /// <summary>The choice that has not been made.</summary>
    public static Chosen<T> Nothing { get; } = new(null);

    /// <summary>Records a value as chosen.</summary>
    /// <param name="value">The value chosen.</param>
    /// <returns>A choice holding <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static Chosen<T> Of(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Chosen<T>(value);
    }

    /// <summary>Whether a value has been chosen.</summary>
    public bool IsMade => _value is not null;

    /// <summary>The breach of reading a choice that was never made.</summary>
    private static readonly Breach NothingChosen = Breach.Of("Nothing has been chosen.");

    /// <summary>The value chosen.</summary>
    /// <exception cref="InvalidOperationException">Nothing has been chosen.</exception>
    public T Value => ValueOr(NothingChosen);

    /// <summary>
    /// Reads the value chosen, reporting a caller's own breach if nothing was chosen, so code that
    /// knows what the missing choice meant (a greeting without a salutation, say) can say so in its
    /// own words instead of the generic "nothing has been chosen".
    /// </summary>
    /// <param name="breach">How to report that nothing was chosen.</param>
    /// <returns>The value chosen.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="breach"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Nothing has been chosen; the message is that of <paramref name="breach"/>.</exception>
    public T ValueOr(Breach breach)
    {
        ArgumentNullException.ThrowIfNull(breach);
        return breach.Unless(_value);
    }

    /// <summary>Asks which part, if any, this choice leaves missing.</summary>
    /// <param name="part">The part this choice is for.</param>
    /// <returns><paramref name="part"/> if nothing has been chosen; otherwise <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="part"/> is <see langword="null"/>.</exception>
    public GreetingPart? Lacking(GreetingPart part)
    {
        ArgumentNullException.ThrowIfNull(part);
        return IsMade ? null : part;
    }
}
