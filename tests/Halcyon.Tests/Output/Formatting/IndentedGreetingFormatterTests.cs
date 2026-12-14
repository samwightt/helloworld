using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class IndentedGreetingFormatterTests
{
    private static readonly Greeting Ada = Greeting.Of(Salutation.Hello, new Recipient("Ada"));

    [Fact]
    public void Format_PutsTheSpacesBeforeTheInnerLine() =>
        Assert.Equal("    Hello, Ada!", new IndentedGreetingFormatter(GreetingLayout.Classic, 4).Format(Ada));

    [Fact]
    public void Constructor_RefusesNoFormatterAndNoSpaces()
    {
        Assert.Throws<ArgumentNullException>(() => new IndentedGreetingFormatter(null!, 2));
        Assert.Equal("spaces", Assert.Throws<ArgumentOutOfRangeException>(() => new IndentedGreetingFormatter(GreetingLayout.Classic, 0)).ParamName);
    }
}
