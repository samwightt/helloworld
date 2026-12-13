namespace HelloWorld.Domain;

/// <summary>
/// The finished line of text a greeting is rendered to (a value object): never null and never
/// blank, so code downstream of rendering does not re-check it. Distinguishes "a greeting that has
/// been rendered" from any other string.
/// </summary>
public sealed record GreetingText : NonBlankValue
{
    /// <summary>Creates greeting text.</summary>
    /// <param name="text">The rendered line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty or only whitespace.</exception>
    public GreetingText(string text) : base(text)
    {
    }
}
