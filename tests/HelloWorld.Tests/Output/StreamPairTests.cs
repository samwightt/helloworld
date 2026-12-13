using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

[Collection("Console")]
public class StreamPairTests
{
    [Fact]
    public void Constructor_ExposesBothStreams()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var pair = new StreamPair(output, error);

        Assert.Same(output, pair.Output);
        Assert.Same(error, pair.Error);
    }

    [Fact]
    public void Constructor_RejectsNullStreams()
    {
        Assert.Throws<ArgumentNullException>(() => new StreamPair(null!, new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => new StreamPair(new StringWriter(), null!));
    }

    [Fact]
    public void ToTerminal_RoutesOutputAndErrorToTheirOwnStreams()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var terminal = new StreamPair(output, error).ToTerminal();
        terminal.Output.WriteLine("out");
        terminal.Error.WriteLine("err");

        Assert.Equal("out\n", output.ToString());
        Assert.Equal("err\n", error.ToString());
    }

    [Fact]
    public void Standard_CapturesTheCurrentConsoleStreams()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter();
        var error = new StringWriter();
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var pair = StreamPair.Standard();

            Assert.Same(Console.Out, pair.Output);
            Assert.Same(Console.Error, pair.Error);
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }
}
