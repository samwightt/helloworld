using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Domain.Construction;

/// <summary>
/// A choice that may not have been made yet (the Option pattern, with each case a subclass so it carries its own behaviour): either nothing, or a value.
/// Lets the builder say "nothing chosen so far" with a type instead of a null field it then has to
/// suppress warnings about, and makes reading a value that was never chosen a clear failure
/// instead of a null reference.
/// </summary>
/// <typeparam name="T">The type of the thing chosen.</typeparam>
internal abstract class Chosen<T>
    where T : class
{
    /// <summary>The breach of reading a choice that was never made.</summary>
    private static readonly Breach NothingChosen = Breach.Of("Nothing has been chosen.");

    /// <summary>Creates a choice; private so the only choices are the nested ones.</summary>
    private Chosen()
    {
    }

    /// <summary>The choice that has not been made.</summary>
    public static Chosen<T> Nothing { get; } = new NothingChoice();

    /// <summary>Records a value as chosen.</summary>
    /// <param name="value">The value chosen.</param>
    /// <returns>A choice holding <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static Chosen<T> Of(T value) => new MadeChoice(Argument.NotNull(value));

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
    public abstract T ValueOr(Breach breach);

    /// <summary>Whether a value has been chosen, for callers that report every missing choice at once instead of failing on the first.</summary>
    public abstract bool IsMade { get; }

    /// <summary>
    /// Reads the value chosen for a part of a greeting, failing with that part's own requirement
    /// ("A greeting needs a recipient.") when nothing was chosen, so a missing part is reported by
    /// the choice that is missing it rather than reconstructed by whoever reads it.
    /// </summary>
    /// <param name="part">The part this choice is for.</param>
    /// <returns>The value chosen.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="part"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Nothing has been chosen; the message is the part's requirement.</exception>
    public abstract T Require(GreetingPart part);

    /// <summary>Asks which part, if any, this choice leaves missing.</summary>
    /// <param name="part">The part this choice is for.</param>
    /// <returns><paramref name="part"/> if nothing has been chosen; otherwise <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="part"/> is <see langword="null"/>.</exception>
    public abstract GreetingPart? Lacking(GreetingPart part);

    /// <summary>Words a choice that has been made, for a message about the choices still missing.</summary>
    /// <param name="part">Which part of the greeting this choice is for.</param>
    /// <returns>For example <c>the recipient is "World"</c>, or <see langword="null"/> when nothing has been chosen.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="part"/> is <see langword="null"/>.</exception>
    public abstract string? Said(GreetingPart part);

    /// <summary>The choice that holds a value.</summary>
    private sealed class MadeChoice : Chosen<T>
    {
        /// <summary>The value chosen.</summary>
        private readonly T _value;

        /// <summary>Creates a made choice.</summary>
        /// <param name="value">The value chosen.</param>
        public MadeChoice(T value)
        {
            _value = value;
        }

        /// <inheritdoc />
        public override T ValueOr(Breach breach)
        {
            Argument.NotNull(breach);
            return _value;
        }

        /// <inheritdoc />
        public override bool IsMade => true;

        /// <inheritdoc />
        public override T Require(GreetingPart part)
        {
            Argument.NotNull(part);
            return _value;
        }

        /// <inheritdoc />
        public override GreetingPart? Lacking(GreetingPart part)
        {
            Argument.NotNull(part);
            return null;
        }

        /// <inheritdoc />
        public override string? Said(GreetingPart part) =>
            $"the {Argument.NotNull(part)} is \"{Text.Lines.LineText.Safely(_value.ToString() ?? string.Empty, QuotedLength)}\"";

        /// <summary>The most visible characters of the chosen value a message quotes.</summary>
        private const int QuotedLength = 30;
    }

    /// <summary>The choice that has not been made.</summary>
    private sealed class NothingChoice : Chosen<T>
    {
        /// <inheritdoc />
        public override T ValueOr(Breach breach) => throw Argument.NotNull(breach).ToException();

        /// <inheritdoc />
        public override bool IsMade => false;

        /// <inheritdoc />
        public override T Require(GreetingPart part)
        {
            var missing = Breach.Of(Argument.NotNull(part).Requirement());
            throw missing.ToException();
        }

        /// <inheritdoc />
        public override GreetingPart? Lacking(GreetingPart part) => Argument.NotNull(part);

        /// <inheritdoc />
        public override string? Said(GreetingPart part)
        {
            Argument.NotNull(part);
            return null;
        }
    }
}
