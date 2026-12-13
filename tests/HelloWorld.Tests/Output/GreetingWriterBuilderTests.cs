using HelloWorld.Domain;
using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class GreetingWriterBuilderTests
{
    private static ILineSink Sink(StringWriter into) => TextWriterLineSink.Over(into);

    [Fact]
    public void Build_WritesGreetingsToTheChosenSinkInTheChosenLayout()
    {
        var output = new StringWriter { NewLine = "\n" };

        GreetingWriterBuilder.Create().WritingTo(Sink(output)).LaidOutBy(new GreetingLayout(" ~ ", ".")).Build().Write(Greeting.HelloWorld);

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void Steps_CanBeTakenInEitherOrder()
    {
        var output = new StringWriter { NewLine = "\n" };

        GreetingWriterBuilder.Create().LaidOutBy(GreetingLayout.Classic).WritingTo(Sink(output)).Build().Write(Greeting.HelloWorld);

        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Build_ReturnsTheSynchronizedStack() =>
        Assert.IsType<SynchronizedGreetingWriter>(
            GreetingWriterBuilder.Create().WritingTo(Sink(new StringWriter())).LaidOutBy(GreetingLayout.Classic).Build());

    [Fact]
    public void Build_WithoutAnOutputNamesTheMissingPart()
    {
        var failure = Assert.Throws<InvalidOperationException>(
            () => GreetingWriterBuilder.Create().LaidOutBy(GreetingLayout.Classic).Build());

        Assert.Contains("output", failure.Message);
    }

    [Fact]
    public void Build_WithoutALayoutNamesTheMissingPart()
    {
        var failure = Assert.Throws<InvalidOperationException>(
            () => GreetingWriterBuilder.Create().WritingTo(Sink(new StringWriter())).Build());

        Assert.Contains("layout", failure.Message);
    }

    [Fact]
    public void Steps_AreImmutable()
    {
        var empty = GreetingWriterBuilder.Create();

        empty.WritingTo(Sink(new StringWriter()));

        Assert.Throws<InvalidOperationException>(() => empty.LaidOutBy(GreetingLayout.Classic).Build());
    }

    [Fact]
    public void Steps_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => GreetingWriterBuilder.Create().WritingTo(null!));
        Assert.Throws<ArgumentNullException>(() => GreetingWriterBuilder.Create().LaidOutBy(null!));
    }
}
