using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class HtmlGreetingFormatterTests
{
    private static Greeting Of(string salutation, string recipient) => Greeting.Of(new Salutation(salutation), new Recipient(recipient));

    [Fact]
    public void Format_WritesAListItem() =>
        Assert.Equal("<li>Hello, Ada!</li>", HtmlGreetingFormatter.Instance.Format(Of("Hello", "Ada")));

    [Fact]
    public void Format_EscapesReservedCharacters() =>
        Assert.Equal("<li>Hi, &lt;b&gt;Ada&lt;/b&gt; &amp; &quot;Co&quot;!</li>", HtmlGreetingFormatter.Instance.Format(Of("Hi", "<b>Ada</b> & \"Co\"")));

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => HtmlGreetingFormatter.Instance.Format(null!));
}
