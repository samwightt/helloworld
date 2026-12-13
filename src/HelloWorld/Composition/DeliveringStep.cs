using HelloWorld.Domain;

namespace HelloWorld.Composition;

/// <summary>The profile step that chooses which greeting the application delivers.</summary>
internal sealed class DeliveringStep : IProfileStep
{
    /// <summary>Supplies the greeting the step chooses.</summary>
    private readonly IGreetingSource _source;

    /// <summary>Creates a step that chooses the given greeting source.</summary>
    /// <param name="source">Supplies the greeting to deliver.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    public DeliveringStep(IGreetingSource source)
    {
        _source = Require.NotNull(source);
    }

    /// <inheritdoc />
    public ApplicationBuilder Apply(ApplicationBuilder builder) => Require.NotNull(builder).Delivering(_source);
}
