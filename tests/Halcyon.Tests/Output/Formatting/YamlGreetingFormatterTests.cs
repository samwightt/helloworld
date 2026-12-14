using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class YamlGreetingFormatterTests
{
    private static Greeting Of(string salutation, string recipient) => Greeting.Of(new Salutation(salutation), new Recipient(recipient));

    [Fact]
    public void Format_WritesAListItemWithAFlowMapping() =>
        Assert.Equal("- {salutation: \"Hello\", recipient: \"Ada\", text: \"Hello, Ada!\"}", YamlGreetingFormatter.Instance.Format(Of("Hello", "Ada")));

    [Fact]
    public void Format_EscapesQuotesAndBackslashesWithYamlEscapes() =>
        Assert.Equal("- {salutation: \"Say\", recipient: \"A\\u0022B\\\\C\", text: \"Say, A\\u0022B\\\\C!\"}", YamlGreetingFormatter.Instance.Format(Of("Say", "A\"B\\C")));

    [Fact]
    public void Format_EscapesNonAsciiTextSoYamlReadsItBack() =>
        Assert.StartsWith("- {salutation: \"\\u4F60\\u597D\", recipient: \"Ada\"", YamlGreetingFormatter.Instance.Format(Of("你好", "Ada")));

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => YamlGreetingFormatter.Instance.Format(null!));
}
