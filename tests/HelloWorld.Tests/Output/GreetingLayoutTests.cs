using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class GreetingLayoutTests
{
    [Fact]
    public void Classic_IsCommaSpaceAndBang()
    {
        Assert.Equal(", ", GreetingLayout.Classic.Separator);
        Assert.Equal("!", GreetingLayout.Classic.Terminator);
    }

    [Fact]
    public void Apply_JoinsPartsWithSeparatorAndTerminator() =>
        Assert.Equal("Hi - Sam.", new GreetingLayout(" - ", ".").Apply("Hi", "Sam"));

    [Fact]
    public void Apply_AllowsEmptyPunctuation() =>
        Assert.Equal("HiSam", new GreetingLayout("", "").Apply("Hi", "Sam"));

    [Fact]
    public void Layouts_WithSamePunctuation_AreEqual() =>
        Assert.Equal(new GreetingLayout(", ", "!"), GreetingLayout.Classic);

    [Fact]
    public void Constructor_RejectsNullSeparator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(null!, "!"));

    [Fact]
    public void Constructor_RejectsNullTerminator() =>
        Assert.Throws<ArgumentNullException>(() => new GreetingLayout(", ", null!));
}
