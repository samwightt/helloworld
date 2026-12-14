using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class GreetingRequestTests
{
    private static Greeting To(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    [Fact]
    public void Greeting_IsTheFirstOfTheGreetings() =>
        Assert.Equal(To("Ada"), new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic).Greeting);

    [Fact]
    public void Singles_SplitsIntoOneRequestPerGreetingInOrder()
    {
        var singles = new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic, 3).Singles();

        Assert.Equal([To("Ada"), To("Grace")], singles.Select(single => single.Greeting));
        Assert.All(singles, single => Assert.Equal(1, single.Times));
    }

    [Fact]
    public void Equality_ComparesGreetingsByValueAndOrder()
    {
        var one = new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic);

        Assert.Equal(one, new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic));
        Assert.Equal(one.GetHashCode(), new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic).GetHashCode());
        Assert.NotEqual(one, new GreetingRequest([To("Grace"), To("Ada")], GreetingLayout.Classic));
        Assert.NotEqual(one, new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic, 2));
        Assert.NotEqual(one, new GreetingRequest([To("Ada"), To("Grace")], new GreetingLayout(", ", ".")));
        Assert.False(one.Equals(null));
    }

    [Fact]
    public void Equality_ComparesTheAlignment()
    {
        var left = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var right = new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, new LineAlignment(GreetingAlignment.Right, 40));

        Assert.NotEqual(left, right);
        Assert.Equal(right, new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, new LineAlignment(GreetingAlignment.Right, 40)));
    }

    [Fact]
    public void Equality_ComparesTheOutputPath()
    {
        var screen = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var file = new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, null, "out.txt");

        Assert.NotEqual(screen, file);
        Assert.Equal(file, new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, null, "out.txt"));
        Assert.Equal(file.GetHashCode(), new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, null, "out.txt").GetHashCode());
    }

    [Fact]
    public void Equality_ComparesTheFrame()
    {
        var plain = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var framed = new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, null, null, false, new LineFrame("> ", ""));

        Assert.NotEqual(plain, framed);
        Assert.Equal(framed, new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, null, null, false, new LineFrame("> ", "")));
    }

    [Fact]
    public void Formatter_FramesTheLayoutThenAlignsTheWholeLine() =>
        Assert.Equal("   > Hello, Ada!", new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, new LineAlignment(GreetingAlignment.Right, 16), null, false, new LineFrame("> ", "")).Formatter.Format(To("Ada")));

    [Fact]
    public void Formatter_IsTheLayoutWhenUnaligned() =>
        Assert.Same(GreetingLayout.Classic, new GreetingRequest(To("Ada"), GreetingLayout.Classic).Formatter);

    [Fact]
    public void Formatter_PlacesTheLayoutsLineWhenAligned() =>
        Assert.Equal("   Hello, Ada!", new GreetingRequest(To("Ada"), GreetingLayout.Classic, 1, new LineAlignment(GreetingAlignment.Right, 14)).Formatter.Format(To("Ada")));

    [Fact]
    public void Constructors_RejectMissingParts()
    {
        Assert.Equal("greetings", Assert.Throws<ArgumentNullException>(() => new GreetingRequest((IReadOnlyList<Greeting>)null!, GreetingLayout.Classic)).ParamName);
        Assert.Equal("greetings", Assert.Throws<ArgumentException>(() => new GreetingRequest(Array.Empty<Greeting>(), GreetingLayout.Classic)).ParamName);
        Assert.Equal("greeting", Assert.Throws<ArgumentNullException>(() => new GreetingRequest((Greeting)null!, GreetingLayout.Classic)).ParamName);
        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => new GreetingRequest(To("Ada"), null!)).ParamName);
    }
}
