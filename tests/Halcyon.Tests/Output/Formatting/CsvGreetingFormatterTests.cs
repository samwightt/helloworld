using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class CsvGreetingFormatterTests
{
    private static Greeting Of(string salutation, string recipient) => Greeting.Of(new Salutation(salutation), new Recipient(recipient));

    [Fact]
    public void Format_WritesThreeFieldsAndQuotesTheSentenceWithItsComma() =>
        Assert.Equal("Hello,Ada,\"Hello, Ada!\"", CsvGreetingFormatter.Instance.Format(Of("Hello", "Ada")));

    [Fact]
    public void Format_QuotesAFieldWithACommaAndDoublesQuotes() =>
        Assert.Equal("Hi,\"Ada, Grace and Linus\",\"Hi, Ada, Grace and Linus!\"", CsvGreetingFormatter.Instance.Format(Of("Hi", "Ada, Grace and Linus")));

    [Fact]
    public void Format_DoublesQuotesInsideAQuotedField() =>
        Assert.Equal("Say,\"A\"\"B\",\"Say, A\"\"B!\"", CsvGreetingFormatter.Instance.Format(Of("Say", "A\"B")));

    [Fact]
    public void Format_KeepsNonAsciiTextAsItIs() =>
        Assert.StartsWith("你好,Ada,", CsvGreetingFormatter.Instance.Format(Of("你好", "Ada")));

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CsvGreetingFormatter.Instance.Format(null!));
}
