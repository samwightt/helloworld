using Halcyon.Output.Formatting;

using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>The profile step that chooses how the delivered greeting is laid out.</summary>
internal sealed class LayoutStep : ChoiceStep<IGreetingFormatter>
{
    /// <summary>Creates a step that chooses the given layout.</summary>
    /// <param name="layout">Renders each greeting to its line of text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public LayoutStep(IGreetingFormatter layout) : base(layout)
    {
    }

    /// <inheritdoc />
    protected override ApplicationBuilder Choose(ApplicationBuilder builder, IGreetingFormatter choice) =>
        builder.LayingOut(choice);
}
