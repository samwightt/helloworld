using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Lines;

public class LineTextTests
{
    [Fact]
    public void ProblemsWith_IsEmptyForAPrintableLine() => Assert.Empty(LineText.ProblemsWith("Hello, 世界"));

    [Fact]
    public void ProblemsWith_ListsLineBreaksBeforeUnprintableCharacters() =>
        Assert.Equal(["a line feed at position 2", "U+001B at position 3"], LineText.ProblemsWith("a\n\u001b"));

    [Fact]
    public void ProblemsWith_ReportsOneKindWhenOnlyOneIsPresent()
    {
        Assert.Equal(["a carriage return at position 1"], LineText.ProblemsWith("\r"));
        Assert.Equal(["U+200B at position 2"], LineText.ProblemsWith("a​"));
    }

    [Fact]
    public void ProblemsWith_RejectsNull() => Assert.Throws<ArgumentNullException>(() => LineText.ProblemsWith(null!));

    [Fact]
    public void Say_JoinsProblemsOrSaysNothingIsWrong()
    {
        Assert.Equal("nothing wrong", LineText.Say([]));
        Assert.Equal("one", LineText.Say(["one"]));
        Assert.Equal("one and also two", LineText.Say(["one", "two"]));
        Assert.Throws<ArgumentNullException>(() => LineText.Say(null!));
    }
}
