using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class CyclingGreetingFormatterTests
{
    private static Greeting Of(string recipient) => Greeting.Of(new Salutation("Hello"), new Recipient(recipient));

    private static IGreetingFormatter Template(string text)
    {
        Assert.True(TemplateGreetingFormatter.TryParse(text, out var formatter, out _, _ => null));
        return formatter!;
    }

    [Fact]
    public void Format_HandsOutTheFormattersInTurnAndWrapsAround()
    {
        var cycle = new CyclingGreetingFormatter([Template("A {name}"), Template("B {name}")]);

        Assert.Equal(["A x", "B x", "A x"], new[] { "x", "x", "x" }.Select(name => cycle.Format(Of(name))));
    }

    [Fact]
    public void Format_WithOneFormatter_AlwaysUsesIt()
    {
        var cycle = new CyclingGreetingFormatter([Template("{name}!")]);

        Assert.Equal(["a!", "b!"], new[] { "a", "b" }.Select(name => cycle.Format(Of(name))));
    }

    [Fact]
    public void Constructor_WithNoFormatters_Throws() =>
        Assert.Throws<ArgumentException>(() => new CyclingGreetingFormatter([]));

    [Fact]
    public void Constructor_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CyclingGreetingFormatter(null!));

    [Fact]
    public void Format_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CyclingGreetingFormatter([Template("{name}")]).Format(null!));
}
