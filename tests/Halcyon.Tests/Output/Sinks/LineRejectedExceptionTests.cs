using Halcyon.Output.Sinks;

namespace Halcyon.Tests.Output.Sinks;

public class LineRejectedExceptionTests
{
    [Fact]
    public void By_KeepsTheCauseAndItsParameterName()
    {
        var cause = new ArgumentException("bad", "line");

        var failure = LineRejectedException.By(new object(), "x", cause, string.Empty);

        Assert.Same(cause, failure.InnerException);
        Assert.Equal("line", failure.ParamName);
        Assert.Contains("refused a line of 1 characters (\"x\"): bad", failure.Message);
    }

    [Fact]
    public void By_NamesTheMissingInput()
    {
        var cause = new ArgumentException("bad");

        Assert.Equal("sink", Assert.Throws<ArgumentNullException>(() => LineRejectedException.By(null!, "x", cause, "")).ParamName);
        Assert.Equal("line", Assert.Throws<ArgumentNullException>(() => LineRejectedException.By(new object(), null!, cause, "")).ParamName);
        Assert.Equal("cause", Assert.Throws<ArgumentNullException>(() => LineRejectedException.By(new object(), "x", null!, "")).ParamName);
        Assert.Equal("history", Assert.Throws<ArgumentNullException>(() => LineRejectedException.By(new object(), "x", cause, null!)).ParamName);
    }
}
