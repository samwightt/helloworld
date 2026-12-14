using Halcyon.Output.Sinks;
using Halcyon.Output.Sinks.Decorators;

namespace Halcyon.Tests.Output.Sinks;

public class LineWriteFailureTests
{
    private sealed class RefusingWriter(Exception failure) : StringWriter
    {
        public override void WriteLine(string? value) => throw failure;
        public override void Flush() => throw failure;
    }

    [Fact]
    public void Explains_AcceptsIoDisposedAndUnsupportedFailures()
    {
        Assert.True(LineWriteException.Explains(new IOException("x")));
        Assert.True(LineWriteException.Explains(new ObjectDisposedException("w")));
        Assert.True(LineWriteException.Explains(new NotSupportedException("x")));
    }

    [Fact]
    public void Explains_RefusesOtherFailuresAndAlreadyWrappedOnes()
    {
        Assert.False(LineWriteException.Explains(new InvalidOperationException()));
        Assert.False(LineWriteException.Explains(new LineWriteException("a", new StringWriter(), new IOException("x"))));
    }

    [Fact]
    public void Explains_RejectsNull() => Assert.Throws<ArgumentNullException>(() => LineWriteException.Explains(null!));

    [Fact]
    public void WriteLine_WrapsAClosedWriterAndNamesItsType()
    {
        var sink = TextWriterLineSink.Over(new RefusingWriter(new ObjectDisposedException("w")));

        var failure = Assert.Throws<LineWriteException>(() => sink.WriteLine("hello"));

        Assert.Contains("ObjectDisposedException", failure.Message);
        Assert.IsType<ObjectDisposedException>(failure.InnerException);
    }

    [Fact]
    public void WriteLine_WrapsIoFailureWithoutTypePrefix()
    {
        var sink = TextWriterLineSink.Over(new RefusingWriter(new IOException("disk full")));

        var failure = Assert.Throws<LineWriteException>(() => sink.WriteLine("hello"));

        Assert.EndsWith(": disk full", failure.Message);
    }

    [Fact]
    public void WriteLine_LetsOtherFailuresThrough() =>
        Assert.Throws<InvalidOperationException>(() =>
            TextWriterLineSink.Over(new RefusingWriter(new InvalidOperationException())).WriteLine("x"));

    [Fact]
    public void Flushing_WrapsAnUnsupportedFlush()
    {
        var writer = new RefusingWriter(new NotSupportedException("no flush"));
        var sink = FlushingLineSink.Over(new FakeSink(), writer);

        var failure = Assert.Throws<LineWriteException>(() => sink.WriteLine("hi"));

        Assert.Contains("NotSupportedException", failure.Message);
    }

    private sealed class FakeSink : ILineSink
    {
        public void WriteLine(string line) { }
    }
}

public class LineWriteHintTests
{
    private sealed class Refusing(Exception failure) : StringWriter
    {
        public override void WriteLine(string? value) => throw failure;
    }

    private static string Message(Exception failure) =>
        Assert.Throws<LineWriteException>(() => TextWriterLineSink.Over(new Refusing(failure)).WriteLine("x")).Message;

    [Fact]
    public void ClosedWriter_SuggestsItWasClosed() =>
        Assert.EndsWith("(probably because the writer was closed before the line was written)", Message(new ObjectDisposedException("w")));

    [Fact]
    public void ReadOnlyWriter_SuggestsItCannotWrite() =>
        Assert.EndsWith("(probably because the writer does not support writing)", Message(new NotSupportedException("n")));

    [Fact]
    public void IoFailure_HasNoHint() =>
        Assert.DoesNotContain("probably", Message(new IOException("full")));

    [Fact]
    public void Explains_NamesTheMissingFailure()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => LineWriteException.Explains(null!));
        Assert.Equal("failure", failure.ParamName);
        Assert.Contains("needs the failure", failure.Message);
    }
}
