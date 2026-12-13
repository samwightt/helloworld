using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// A named preset of builder choices, so "how the real application is configured" is a value
/// with a name rather than a chain of fluent calls repeated wherever the application is built.
/// The <see cref="Production"/> profile is what the executable runs with; tests and future entry
/// points can supply their own profiles without touching the factories.
/// </summary>
internal sealed class ApplicationProfile
{
    /// <summary>The configuration the real executable runs with: failures are reported on the error sink.</summary>
    public static ApplicationProfile Production { get; } = new(
        builder => builder.HandlingFailures(FailureHandling.Report), nameof(Production));

    /// <summary>Applies the preset's choices to a builder.</summary>
    private readonly Func<ApplicationBuilder, ApplicationBuilder> _configure;

    /// <summary>The profile's name, for diagnostics.</summary>
    private readonly string _name;

    /// <summary>Creates a profile from the way it configures a builder.</summary>
    /// <param name="configure">Applies the preset's choices to a builder.</param>
    /// <param name="name">The profile's name.</param>
    private ApplicationProfile(Func<ApplicationBuilder, ApplicationBuilder> configure, string name)
    {
        _configure = configure;
        _name = name;
    }

    /// <summary>Configures a builder with this profile's choices.</summary>
    /// <param name="builder">The builder to configure.</param>
    /// <returns>A new, configured builder; <paramref name="builder"/> is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder Configure(ApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return _configure(builder);
    }

    /// <summary>
    /// Starts a builder for a terminal already configured with this profile, so callers that just
    /// want "the application under this profile" need not spell out the starting builder.
    /// </summary>
    /// <param name="terminal">Where the application's output and failure reports go.</param>
    /// <returns>A builder over <paramref name="terminal"/> with this profile's choices applied.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public ApplicationBuilder BuilderOn(Terminal terminal) => Configure(ApplicationBuilder.On(terminal));

    /// <summary>Returns the profile's name.</summary>
    public override string ToString() => _name;
}
