using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Output.Formatting;

/// <summary>
/// The punctuation that joins and closes a rendered greeting: what goes between
/// the salutation and the recipient, and what ends the line. A value object, so
/// the layout is data that can be named, shared and compared instead of string
/// literals buried in a formatter. As an <see cref="IGreetingFormatter"/> it renders
/// greetings itself, so no separate formatter class has to forward to it.
/// </summary>
public sealed record GreetingLayout : IGreetingFormatter
{
    /// <summary>The classic layout: <c>Hello, World!</c>.</summary>
    public static GreetingLayout Classic { get; } = From(Punctuation.Standard());

    /// <summary>Creates a layout that applies the domain's punctuation, the inverse of <see cref="ToPunctuation"/>.</summary>
    /// <param name="punctuation">The separator and terminator to apply.</param>
    /// <returns>A layout whose separator and terminator are those of <paramref name="punctuation"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="punctuation"/> is <see langword="null"/>.</exception>
    public static GreetingLayout From(Punctuation punctuation)
    {
        if (punctuation is null)
        {
            throw new ArgumentNullException(nameof(punctuation), "A greeting layout cannot be made without punctuation.");
        }

        return new GreetingLayout(punctuation);
    }

    /// <summary>The punctuation this layout applies; the layout is that value plus the ability to render with it.</summary>
    private readonly Punctuation _punctuation;

    /// <summary>Creates a layout around ready-made punctuation, the one place the pieces are stored.</summary>
    /// <param name="punctuation">The separator and terminator to apply.</param>
    private GreetingLayout(Punctuation punctuation) => _punctuation = punctuation;

    /// <summary>Creates a layout from its two pieces of punctuation.</summary>
    /// <param name="separator">Text placed between the salutation and the recipient.</param>
    /// <param name="terminator">Text placed after the recipient.</param>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public GreetingLayout(string separator, string terminator) : this(new Punctuation(separator, terminator))
    {
    }

    /// <summary>Text placed between the salutation and the recipient.</summary>
    public string Separator => _punctuation.Separator;

    /// <summary>Text placed after the recipient.</summary>
    public string Terminator => _punctuation.Terminator;

    /// <summary>
    /// Expresses the layout's separator and terminator as the domain's <see cref="Punctuation"/>,
    /// so the layout hands the greeting one typed value instead of two loose strings.
    /// </summary>
    /// <returns>Punctuation carrying <see cref="Separator"/> and <see cref="Terminator"/>.</returns>
    public Punctuation ToPunctuation() => _punctuation;

    /// <summary>Lays out a greeting: its salutation, the separator, its recipient, then the terminator.</summary>
    /// <param name="greeting">The greeting to lay out.</param>
    /// <returns>The laid-out text, e.g. <c>Hello, World!</c> for <see cref="Classic"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public string Format(Greeting greeting) => Render(greeting).ToString();

    /// <summary>Lays out a greeting as domain <see cref="GreetingText"/>, keeping the guarantee that it is real text.</summary>
    /// <param name="greeting">The greeting to lay out.</param>
    /// <returns>The laid-out greeting, e.g. <c>Hello, World!</c> for <see cref="Classic"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public GreetingText Render(Greeting greeting)
    {
        if (greeting is null)
        {
            throw new ArgumentNullException(nameof(greeting), "A greeting layout has no greeting to lay out.");
        }

        return greeting.Render(ToPunctuation());
    }
}
