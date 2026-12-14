using Halcyon.Domain;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Decorators;

namespace Halcyon.Tests.Output.Writers.Decorators;

public class CompositeGreetingWriterTests
{
    private sealed class Recording(string name, List<string> log) : IGreetingWriter
    {
        public void Write(Greeting greeting) => log.Add($"{name}:{greeting.Recipient}");
    }

    private sealed class Failing : IGreetingWriter
    {
        public void Write(Greeting greeting) => throw new InvalidOperationException("down");
    }

    [Fact]
    public void Write_DeliversToEveryWriterInOrder()
    {
        var log = new List<string>();

        CompositeGreetingWriter.Of(new Recording("a", log), new Recording("b", log)).Write(Greeting.HelloWorld);

        Assert.Equal(["a:World", "b:World"], log);
    }

    [Fact]
    public void Write_WithNoWritersDoesNothing() =>
        CompositeGreetingWriter.Of().Write(Greeting.HelloWorld);

    [Fact]
    public void Write_StillReachesLaterWritersAfterAFailure()
    {
        var log = new List<string>();
        var composite = CompositeGreetingWriter.Of(new Recording("a", log), new Failing(), new Recording("c", log));

        Assert.Throws<InvalidOperationException>(() => composite.Write(Greeting.HelloWorld));
        Assert.Equal(["a:World", "c:World"], log);
    }

    [Fact]
    public void Write_NamesEachFailingWriterWhenSeveralFail()
    {
        var composite = CompositeGreetingWriter.Of(new Failing(), new Recording("b", new List<string>()), new Failing());

        var failure = Assert.ThrowsAny<AggregateException>(() => composite.Write(Greeting.HelloWorld));

        Assert.Contains("#1 Failing", failure.Message);
        Assert.Contains("#3 Failing", failure.Message);
        Assert.DoesNotContain("#2", failure.Message);
    }

    [Fact]
    public void Write_RejectsNullGreeting() =>
        Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Of().Write(null!));

    [Fact]
    public void Of_RejectsNullArrayAndNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Of(null!));
        Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Of(new IGreetingWriter[] { null! }));
    }

    [Fact]
    public void Of_CopiesTheArray()
    {
        var log = new List<string>();
        var writers = new IGreetingWriter[] { new Recording("a", log) };
        var composite = CompositeGreetingWriter.Of(writers);

        writers[0] = new Recording("z", log);
        composite.Write(Greeting.HelloWorld);

        Assert.Equal(["a:World"], log);
    }

    [Fact]
    public void Then_AppendsAWriterAndLeavesTheOriginalUnchanged()
    {
        var log = new List<string>();
        var original = CompositeGreetingWriter.Of(new Recording("a", log));

        var extended = original.Then(new Recording("b", log));
        extended.Write(Greeting.HelloWorld);
        original.Write(Greeting.HelloWorld);

        Assert.Equal(["a:World", "b:World", "a:World"], log);
    }

    [Fact]
    public void Then_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Of().Then(null!));

    [Fact]
    public void Over_DeliversToTheOneWriter()
    {
        var log = new List<string>();

        CompositeGreetingWriter.Over(new Recording("a", log)).Write(Greeting.HelloWorld);

        Assert.Equal(["a:World"], log);
    }

    [Fact]
    public void Over_CanBeExtendedWithMoreDestinationsInOrder()
    {
        var log = new List<string>();

        CompositeGreetingWriter.Over(new Recording("a", log)).Then(new Recording("b", log)).Write(Greeting.HelloWorld);

        Assert.Equal(["a:World", "b:World"], log);
    }

    [Fact]
    public void Over_RejectsANullWriter() =>
        Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Over(null!));

    [Fact]
    public void Write_NamesTheCompositeWhenTheGreetingIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CompositeGreetingWriter.Of().Write(null!));

        Assert.Contains("CompositeGreetingWriter was asked to write a missing greeting.", failure.Message);
    }
}
