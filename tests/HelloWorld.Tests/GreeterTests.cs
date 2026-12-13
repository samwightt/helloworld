namespace HelloWorld.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_WithoutName_SaysHelloWorld() =>
        Assert.Equal("Hello, World!", Greeter.Greet());

    [Theory]
    [InlineData("Sam", "Hello, Sam!")]
    [InlineData("C#", "Hello, C#!")]
    public void Greet_WithName_GreetsThatName(string name, string expected) =>
        Assert.Equal(expected, Greeter.Greet(name));
}
