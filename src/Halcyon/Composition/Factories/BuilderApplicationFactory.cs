using Halcyon.Composition.Hosting;
using Halcyon.Composition.Support;
using Halcyon.Application;
using Halcyon.Composition.Profiles;

namespace Halcyon.Composition.Factories;

/// <summary>
/// An <see cref="IApplicationFactory"/> backed by an <see cref="ApplicationBuilder"/> (an
/// Adapter): every <see cref="Create"/> asks the builder for a fresh application. Lets anything that
/// holds a configured builder be handed to code that only knows the factory seam, such as
/// <see cref="ApplicationHost"/>, without that code learning about builders.
/// </summary>
internal sealed class BuilderApplicationFactory : IApplicationFactory
{
    /// <summary>The configured builder each application is created from.</summary>
    private readonly ApplicationBuilder _builder;

    /// <summary>Creates a factory over the given builder.</summary>
    /// <param name="builder">The configured builder to create applications from.</param>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
    public BuilderApplicationFactory(ApplicationBuilder builder)
    {
        _builder = Require.NotNull(builder, typeof(BuilderApplicationFactory));
    }

    /// <inheritdoc />
    public IApplication Create() => _builder.Create();
}
