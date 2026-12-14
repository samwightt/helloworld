using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class FailureMessageTests
{
    [Fact]
    public void From_CarriesTheExceptionMessage()
    {
        var message = FailureMessage.From(new InvalidOperationException("boom"));

        Assert.Equal("boom", message.Text);
        Assert.Equal("boom", message.ToString());
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => FailureMessage.From(null!));

    [Fact]
    public void Messages_AreComparedByText() =>
        Assert.Equal(FailureMessage.From(new Exception("same")), FailureMessage.From(new ArgumentException("same")));

    [Fact]
    public void FailureLayout_FormatsThroughTheMessage() =>
        Assert.Equal("error: boom", FailureLayout.Error.Format(new Exception("boom")));

    [Fact]
    public void From_ADoubleFailure_WordsBothCauses()
    {
        var doubled = new DoubleFailureException(new InvalidOperationException("run broke"), new IOException("report broke"));

        Assert.Equal("run broke (and handling it failed: report broke)", FailureMessage.From(doubled).Text);
    }

    [Fact]
    public void From_PutsALineBrokenMessageOnOneLine() =>
        Assert.Equal("first second third", FailureMessage.From(new Exception("first\r\n  second\n\tthird\n")).Text);

    [Fact]
    public void From_NamesTheFailureWhenItsMessageIsBlank() =>
        Assert.Equal("BlankFailure", FailureMessage.From(new BlankFailure()).Text);

    [Fact]
    public void From_CutsAVeryLongMessageWithAnEllipsis()
    {
        var text = FailureMessage.From(new Exception(new string('a', 1000))).Text;

        Assert.Equal(FailureMessage.LongestShown, text.Length);
        Assert.EndsWith("…", text);
    }

    [Fact]
    public void From_KeepsAMessageOfExactlyTheLimit() =>
        Assert.Equal(FailureMessage.LongestShown, FailureMessage.From(new Exception(new string('a', FailureMessage.LongestShown))).Text.Length);

    [Fact]
    public void From_ADoubleFailure_TidiesBothCauses()
    {
        var doubled = new DoubleFailureException(new Exception("run\nbroke"), new BlankFailure());

        Assert.Equal("run broke (and handling it failed: BlankFailure)", FailureMessage.From(doubled).Text);
    }

    [Fact]
    public void From_FollowsTheChainOfCauses() =>
        Assert.Equal(
            "outer (caused by: middle (caused by: root))",
            FailureMessage.From(new Exception("outer", new Exception("middle", new Exception("root")))).Text);

    [Fact]
    public void From_StopsFollowingCausesAfterThree() =>
        Assert.Equal(
            "a (caused by: b (caused by: c (caused by: d)))",
            FailureMessage.From(new Exception("a", new Exception("b", new Exception("c", new Exception("d", new Exception("e")))))).Text);

    [Fact]
    public void From_DoesNotRepeatTheMembersOfAnAggregate()
    {
        var aggregate = new AggregateException("many", new Exception("one"));

        Assert.StartsWith("many", FailureMessage.From(aggregate).Text);
        Assert.Equal(1, FailureMessage.From(aggregate).Text.Split("one").Length - 1);
    }

    [Fact]
    public void From_ADoubleFailure_FollowsTheCausesOfEachSide()
    {
        var doubled = new DoubleFailureException(new Exception("run", new Exception("why")), new Exception("report"));

        Assert.Equal("run (caused by: why) (and handling it failed: report)", FailureMessage.From(doubled).Text);
    }

    private sealed class BlankFailure : IOException
    {
        public override string Message => "  \n ";
    }

    [Fact]
    public void From_ANestedDoubleFailure_SaysHowManyHandlersFailedAndWhatStartedIt()
    {
        var once = new DoubleFailureException(new IOException("the run"), new InvalidOperationException("handler 1"));
        var twice = new DoubleFailureException(once, new TimeoutException("handler 2"));

        var text = FailureMessage.From(twice).Text;

        Assert.EndsWith("[2 handlers failed in turn, after: the run]", text);
        Assert.DoesNotContain("handlers failed in turn", FailureMessage.From(once).Text);
    }

    [Fact]
    public void From_SaysThereIsNoFailure()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => FailureMessage.From(null!));

        Assert.Contains("cannot be made from a missing failure", failure.Message);
    }
}
