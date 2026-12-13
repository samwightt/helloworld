namespace HelloWorld.Domain;

/// <summary>Creates greeting messages.</summary>
public interface IGreeter
{
    /// <summary>Creates a greeting for the given recipient.</summary>
    /// <param name="recipient">Who is being greeted.</param>
    /// <returns>The greeting addressed to <paramref name="recipient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    Greeting Greet(Recipient recipient);
}
