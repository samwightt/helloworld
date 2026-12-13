using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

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
}
