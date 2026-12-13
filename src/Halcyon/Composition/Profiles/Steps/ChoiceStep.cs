
using Halcyon.Composition.Support;
using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>
/// Template Method base for profile steps that make exactly one choice: it holds the chosen value,
/// validates it once at construction and the builder on every application, and leaves concrete steps
/// to say only how the choice is made on a builder. Keeps every single-choice step identical in how it
/// stores and guards its value.
/// </summary>
/// <typeparam name="TChoice">The type of the value the step chooses.</typeparam>
internal abstract class ChoiceStep<TChoice> : IProfileStep
    where TChoice : class
{
    /// <summary>The value the step chooses.</summary>
    private readonly TChoice _choice;

    /// <summary>Stores the chosen value.</summary>
    /// <param name="choice">The value the step chooses.</param>
    /// <exception cref="ArgumentNullException"><paramref name="choice"/> is <see langword="null"/>.</exception>
    protected ChoiceStep(TChoice choice)
    {
        _choice = Require.NotNull(choice);
    }

    /// <summary>The name of the aspect every step choosing a <typeparamref name="TChoice"/> decides: the type of the choice.</summary>
    public static string Aspect => typeof(TChoice).Name;

    /// <summary>The one aspect this step chooses, named by the type of the choice.</summary>
    public IReadOnlyCollection<string> Aspects { get; } = [Aspect];

    /// <summary>Validates the builder, then makes the step's choice on it.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>A new builder with the choice made; <paramref name="builder"/> is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Apply(ApplicationBuilder builder) => Choose(Require.NotNull(builder), _choice);

    /// <summary>Makes the choice on a validated builder.</summary>
    /// <param name="builder">The builder to configure; never <see langword="null"/>.</param>
    /// <param name="choice">The chosen value; never <see langword="null"/>.</param>
    /// <returns>The builder with the choice made.</returns>
    protected abstract ApplicationBuilder Choose(ApplicationBuilder builder, TChoice choice);
}
