using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class ClippedGreetingFormatterTests
{
    private static readonly Greeting Ada = Greeting.Of(Salutation.Hello, new Recipient("Ada"));

    [Fact]
    public void Format_LeavesALineThatFits() =>
        Assert.Equal("Hello, Ada!", new ClippedGreetingFormatter(GreetingLayout.Classic, 11).Format(Ada));

    [Fact]
    public void Format_CutsALongLineAndEndsItWithAnEllipsis() =>
        Assert.Equal("Hello...", new ClippedGreetingFormatter(GreetingLayout.Classic, 8).Format(Ada));

    [Fact]
    public void Format_CountsVisibleCharactersNotCodeUnits()
    {
        var greeting = Greeting.Of(new Salutation("Hola"), new Recipient("\u00e9\u00e9\u00e9\u00e9"));
        Assert.Equal("Hola, \u00e9...", new ClippedGreetingFormatter(GreetingLayout.Classic, 10).Format(greeting));
    }

    [Fact]
    public void Constructor_RefusesNoFormatterAndNoRoomForTheEllipsis()
    {
        Assert.Throws<ArgumentNullException>(() => new ClippedGreetingFormatter(null!, 5));
        Assert.Equal("limit", Assert.Throws<ArgumentOutOfRangeException>(() => new ClippedGreetingFormatter(GreetingLayout.Classic, 2)).ParamName);
    }
}
