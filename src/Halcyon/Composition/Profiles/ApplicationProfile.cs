using Halcyon.Composition.Factories;
using Halcyon.Composition.Profiles.Steps;
using Halcyon.Composition.Support;
using Halcyon.Domain;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Decoration;

namespace Halcyon.Composition.Profiles;

/// <summary>
/// A named preset of builder choices, so "how the real application is configured" is a value
/// with a name rather than a chain of fluent calls repeated wherever the application is built.
/// The <see cref="Production"/> profile is what the executable runs with; tests and future entry
/// points can supply their own profiles without touching the factories.
/// </summary>
internal abstract class ApplicationProfile : NamedChoice
{
    /// <summary>The configuration the real executable runs with: failures are reported on the error sink.</summary>
    public static ApplicationProfile Production { get; } = new ProductionProfile();

    /// <summary>Creates a profile with the given name; private so the only profiles are the nested ones.</summary>
    /// <param name="name">The profile's name.</param>
    private ApplicationProfile(string name) : base(name)
    {
    }

    /// <summary>Configures a builder with this profile's choices.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>A new, configured builder; <paramref name="builder"/> is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The profile leaves a required aspect undecided.</exception>
    public ApplicationBuilder Configure(ApplicationBuilder builder)
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder), $"The {this} profile has no application builder to configure.");
        }

        return ProfileRequirements.Standard.Verify(ConfigureCore(builder), ToString());
    }

    /// <summary>Applies the preset's choices to a validated builder.</summary>
    /// <param name="builder">The builder to configure; never <see langword="null"/>.</param>
    /// <returns>The configured builder.</returns>
    protected abstract ApplicationBuilder ConfigureCore(ApplicationBuilder builder);

    /// <summary>
    /// Starts a builder for a terminal already configured with this profile, so callers that just
    /// want "the application under this profile" need not spell out the starting builder.
    /// </summary>
    /// <param name="terminal">Where the application's output and failure reports go.</param>
    /// <returns>A builder over <paramref name="terminal"/> with this profile's choices applied.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder BuilderOn(Terminal terminal) => Configure(ApplicationBuilder.On(terminal));

    /// <summary>
    /// Creates a factory for a terminal that builds applications under this profile, so a caller
    /// that only needs the factory seam never touches builders at all.
    /// </summary>
    /// <param name="terminal">Where the application's output and failure reports go.</param>
    /// <returns>A factory creating applications configured by this profile.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public IApplicationFactory FactoryOn(Terminal terminal) => BuilderOn(terminal).AsFactory();

    /// <summary>The production preset: the default greeting, and failures reported on the terminal's error sink.</summary>
    private sealed class ProductionProfile : ApplicationProfile
    {
        /// <summary>The choices the preset makes, in order.</summary>
        private static readonly StepSequence Steps = ProfileRequirements.Standard.Verify(StepSequence.Empty
            .Then(new DeliveringStep(Greeting.HelloWorld.ToSource()))
            .Then(new LayoutStep(GreetingLayout.Classic))
            .Then(new FailureHandlingStep(FailureHandling.Report)));

        /// <summary>Creates the profile.</summary>
        public ProductionProfile() : base(nameof(Production))
        {
        }

        /// <inheritdoc />
        protected override ApplicationBuilder ConfigureCore(ApplicationBuilder builder) =>
            builder.Then(Steps);
    }
}
