using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Renders greetings as plain text using a <see cref="GreetingLayout"/> (by default <c>Salutation, Recipient!</c>).</summary>
internal sealed class PlainGreetingFormatter : IGreetingFormatter
{
    /// <summary>The punctuation applied around the greeting's parts.</summary>
    private readonly GreetingLayout _layout;

    /// <summary>Creates a formatter that uses <see cref="GreetingLayout.Classic"/>.</summary>
    public PlainGreetingFormatter() : this(GreetingLayout.Classic)
    {
    }

    /// <summary>Creates a formatter that uses the given layout.</summary>
    /// <param name="layout">The punctuation to apply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> is <see langword="null"/>.</exception>
    public PlainGreetingFormatter(GreetingLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        _layout = layout;
    }

    /// <inheritdoc />
    public string Format(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return _layout.Apply(greeting.Salutation.Text, greeting.Recipient.Name);
    }
}
