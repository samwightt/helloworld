using System.Xml.Linq;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class XmlGreetingFormatterTests
{
    private static Greeting Of(string salutation, string recipient) => Greeting.Of(new Salutation(salutation), new Recipient(recipient));

    [Fact]
    public void Format_WritesAnElementWithAttributesAndText() =>
        Assert.Equal(
            "<greeting salutation=\"Hello\" recipient=\"Ada\">Hello, Ada!</greeting>",
            XmlGreetingFormatter.Instance.Format(Of("Hello", "Ada")));

    [Fact]
    public void Format_EscapesReservedCharactersSoTheLineParses()
    {
        var line = XmlGreetingFormatter.Instance.Format(Of("A&B", "<\"x\" 'y'>"));

        var element = XElement.Parse(line);
        Assert.Equal("A&B", (string?)element.Attribute("salutation"));
        Assert.Equal("<\"x\" 'y'>", (string?)element.Attribute("recipient"));
        Assert.Equal("A&B, <\"x\" 'y'>!", element.Value);
        Assert.DoesNotContain('\n', line);
    }

    [Fact]
    public void Format_KeepsNonAsciiTextAsItIs() =>
        Assert.Contains("你好", XmlGreetingFormatter.Instance.Format(Of("你好", "Ada")));

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => XmlGreetingFormatter.Instance.Format(null!));
}
