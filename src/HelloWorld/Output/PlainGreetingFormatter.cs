using HelloWorld.Domain;

namespace HelloWorld.Output;

/// <summary>Renders greetings in the classic <c>Salutation, Recipient!</c> form.</summary>
public sealed class PlainGreetingFormatter : IGreetingFormatter
{
    /// <inheritdoc />
    public string Format(Greeting greeting)
    {
        ArgumentNullException.ThrowIfNull(greeting);
        return $"{greeting.Salutation.Text}, {greeting.Recipient.Name}!";
    }
}
