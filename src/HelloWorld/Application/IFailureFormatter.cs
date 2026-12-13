namespace HelloWorld.Application;

/// <summary>Renders a failure as display text, so how a failure reads can vary independently of where it is written.</summary>
public interface IFailureFormatter
{
    /// <summary>Renders the failure as a single line of text.</summary>
    /// <param name="failure">The exception that stopped the application.</param>
    /// <returns>The text representation of <paramref name="failure"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    string Format(Exception failure);
}
