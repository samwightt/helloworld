using Halcyon.Domain.Sources;

using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>The profile step that chooses which greeting the application delivers.</summary>
internal sealed class DeliveringStep : ChoiceStep<IGreetingSource>
{
    /// <summary>Creates a step that chooses the given greeting source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public DeliveringStep(IGreetingSource source) : base(source)
    {
    }

    /// <inheritdoc />
    protected override ApplicationBuilder Choose(ApplicationBuilder builder, IGreetingSource choice) =>
        builder.Delivering(choice);
}
