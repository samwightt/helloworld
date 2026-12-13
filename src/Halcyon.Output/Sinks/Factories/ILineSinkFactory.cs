namespace Halcyon.Output.Sinks.Factories;

/// <summary>Creates the line sinks a terminal writes to (the Abstract Factory pattern), so how a writer becomes a sink is a replaceable choice.</summary>
internal interface ILineSinkFactory
{
    /// <summary>Creates a sink that writes lines to a text writer.</summary>
    /// <param name="writer">The destination for lines.</param>
    /// <returns>A sink over <paramref name="writer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    ILineSink Create(TextWriter writer);
}
