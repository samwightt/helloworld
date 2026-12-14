using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain.Rendering;

public class TerminatorTests
{
    [Fact]
    public void Text_IsTheGivenText() => Assert.Equal("!", new Terminator("!").Text);

    [Fact]
    public void Constructor_AcceptsEmptyText() => Assert.Equal(string.Empty, new Terminator("").Text);

    [Fact]
    public void Constructor_RejectsNull() => Assert.Throws<ArgumentNullException>(() => new Terminator(null!));

    [Fact]
    public void End_AppendsTheTerminator() => Assert.Equal("Hi!", new Terminator("!").End("Hi"));

    [Fact]
    public void End_RejectsNull() => Assert.Throws<ArgumentNullException>(() => new Terminator("!").End(null!));

    [Fact]
    public void Terminators_WithTheSameTextAreEqual() => Assert.Equal(new Terminator("?"), new Terminator("?"));

    [Fact]
    public void ToString_IsTheText() => Assert.Equal("?", new Terminator("?").ToString());

    [Fact]
    public void ExclamationMark_IsTheStandardText() => Assert.Equal("!", Terminator.ExclamationMark().Text);

    [Fact]
    public void ExclamationMark_EqualsOneBuiltFromThatText() => Assert.Equal(new Terminator("!"), Terminator.ExclamationMark());

    [Fact]
    public void End_NamesTheTerminatorAndWhatItWasToEnd()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Terminator.ExclamationMark().End(null!));

        Assert.Equal("text", failure.ParamName);
        Assert.Contains("A terminator (\"!\") cannot end a missing text.", failure.Message);
    }
}
