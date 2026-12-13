
using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Profiles.Steps;

/// <summary>
/// One choice a profile makes on an <see cref="ApplicationBuilder"/>, as an object (a Command on
/// the builder). Profiles are lists of steps, so each choice is a small, named, testable unit
/// instead of a call buried inside a profile's body.
/// </summary>
internal interface IProfileStep
{
    /// <summary>
    /// The aspects of an application this step chooses (the kind of thing it decides, such as the
    /// layout), so a sequence of steps can refuse to decide the same aspect twice instead of letting
    /// the later step silently overwrite the earlier one. A step that chooses nothing by itself has none.
    /// </summary>
    IReadOnlyCollection<string> Aspects => [];

    /// <summary>Applies this step's choice to a builder.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>A new builder with the choice made; <paramref name="builder"/> is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    ApplicationBuilder Apply(ApplicationBuilder builder);
}
