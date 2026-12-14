using System.Text.Json;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class JsonGreetingFormatterTests
{
    private static Greeting Of(string salutation, string recipient) => Greeting.Of(new Salutation(salutation), new Recipient(recipient));

    [Fact]
    public void Format_WritesTheThreeFieldsOnOneLine() =>
        Assert.Equal(
            "{\"salutation\":\"Hello\",\"recipient\":\"Ada\",\"text\":\"Hello, Ada!\"}",
            JsonGreetingFormatter.Instance.Format(Of("Hello", "Ada")));

    [Fact]
    public void Format_EscapesQuotesAndBackslashes()
    {
        var line = JsonGreetingFormatter.Instance.Format(Of("Say \"hi\"", "A\\B"));

        using var document = JsonDocument.Parse(line);
        Assert.Equal("Say \"hi\"", document.RootElement.GetProperty("salutation").GetString());
        Assert.Equal("A\\B", document.RootElement.GetProperty("recipient").GetString());
        Assert.DoesNotContain('\n', line);
    }

    [Fact]
    public void Format_EscapesNonAsciiSoTheLineIsPlainAscii()
    {
        var line = JsonGreetingFormatter.Instance.Format(Of("\u4f60\u597d", "Ada"));

        Assert.All(line, character => Assert.True(character is >= ' ' and <= '~', $"U+{(int)character:X4}"));
        using var document = JsonDocument.Parse(line);
        Assert.Equal("\u4f60\u597d", document.RootElement.GetProperty("salutation").GetString());
    }

    [Fact]
    public void Format_TextIsAlwaysTheClassicSentence()
    {
        using var document = JsonDocument.Parse(JsonGreetingFormatter.Instance.Format(Of("Howdy", "Sam")));

        Assert.Equal("Howdy, Sam!", document.RootElement.GetProperty("text").GetString());
    }

    [Fact]
    public void Format_RejectsNull() =>
        Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => JsonGreetingFormatter.Instance.Format(null!)).ParamName);
}
